using System;
using System.Collections.Generic;

namespace SideDock.Host;

internal static partial class Program
{
    private static class H264SpsLowLatencyPatcher
    {
        private static readonly object CacheLock = new();
        private static readonly Dictionary<string, byte[]> PatchedSpsCache = new(StringComparer.Ordinal);

        public static byte[] PatchAnnexBIfNeeded(byte[] payload, bool isKeyFrame)
        {
            if (payload.Length < 8)
            {
                return payload;
            }

            if (!isKeyFrame && !StartsWithSps(payload))
            {
                return payload;
            }

            try
            {
                var start = FindStartCode(payload, 0, out var startCodeLen);
                if (start < 0)
                {
                    return payload;
                }

                List<(int Start, int StartCodeLen, int NalStart, int NalEnd, byte[]? PatchedNal)>? nals = null;
                var anyChanged = false;
                var cursor = start;
                var curStartCodeLen = startCodeLen;

                while (cursor >= 0)
                {
                    var nalStart = cursor + curStartCodeLen;
                    var next = FindStartCode(payload, nalStart, out var nextStartCodeLen);
                    var nalEnd = next >= 0 ? next : payload.Length;
                    byte[]? patchedNal = null;
                    if (nalEnd > nalStart && (payload[nalStart] & 0x1F) == 7)
                    {
                        var origNal = payload.AsSpan(nalStart, nalEnd - nalStart);
                        var candidate = GetOrPatchSpsNal(origNal);
                        if (!candidate.AsSpan().SequenceEqual(origNal))
                        {
                            patchedNal = candidate;
                            anyChanged = true;
                        }
                    }

                    nals ??= new List<(int, int, int, int, byte[]?)>(4);
                    nals.Add((cursor, curStartCodeLen, nalStart, nalEnd, patchedNal));
                    cursor = next;
                    curStartCodeLen = nextStartCodeLen;
                }

                if (!anyChanged || nals is null)
                {
                    return payload;
                }

                var output = new List<byte>(payload.Length + 16);
                if (nals[0].Start > 0)
                {
                    for (var i = 0; i < nals[0].Start; i++)
                    {
                        output.Add(payload[i]);
                    }
                }

                foreach (var nal in nals)
                {
                    for (var i = 0; i < nal.StartCodeLen; i++)
                    {
                        output.Add(payload[nal.Start + i]);
                    }

                    if (nal.PatchedNal is not null)
                    {
                        output.AddRange(nal.PatchedNal);
                    }
                    else
                    {
                        for (var i = nal.NalStart; i < nal.NalEnd; i++)
                        {
                            output.Add(payload[i]);
                        }
                    }
                }

                return output.ToArray();
            }
            catch
            {
                return payload;
            }
        }

        private static bool StartsWithSps(byte[] payload)
        {
            var limit = Math.Min(payload.Length - 4, 24);
            for (var i = 0; i <= limit; i++)
            {
                if (payload[i] == 0 && payload[i + 1] == 0)
                {
                    if (payload[i + 2] == 1 && i + 3 < payload.Length && (payload[i + 3] & 0x1F) == 7)
                    {
                        return true;
                    }

                    if (payload[i + 2] == 0 && payload[i + 3] == 1 && i + 4 < payload.Length && (payload[i + 4] & 0x1F) == 7)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static byte[] GetOrPatchSpsNal(ReadOnlySpan<byte> originalNal)
        {
            var key = Convert.ToHexString(originalNal);
            lock (CacheLock)
            {
                if (PatchedSpsCache.TryGetValue(key, out var cached))
                {
                    return cached;
                }
            }

            var result = TryPatchSpsNal(originalNal, out var summary) ? summary.PatchedNal : originalNal.ToArray();
            lock (CacheLock)
            {
                if (PatchedSpsCache.Count > 32)
                {
                    PatchedSpsCache.Clear();
                }

                PatchedSpsCache[key] = result;
            }

            if (summary.Valid)
            {
                Log(
                    "VIDEO SPS",
                    $"profile={summary.ProfileIdc} level={summary.LevelIdc} refFrames={summary.MaxNumRefFrames} " +
                    $"origVui={summary.OrigVuiPresent} origRestriction={summary.OrigRestrictionPresent} " +
                    $"origReorder={summary.OrigReorderFrames} origBuffering={summary.OrigDecBuffering} " +
                    $"patched={summary.WasModified} targetBuffering={summary.TargetDecBuffering} " +
                    $"bytes={originalNal.Length}->{result.Length}");
            }

            return result;
        }

        private readonly record struct SpsPatchSummary(
            bool Valid,
            bool WasModified,
            int ProfileIdc,
            int LevelIdc,
            uint MaxNumRefFrames,
            bool OrigVuiPresent,
            bool OrigRestrictionPresent,
            int OrigReorderFrames,
            int OrigDecBuffering,
            uint TargetDecBuffering,
            byte[] PatchedNal);

        private readonly record struct SpsParsedInfo(
            int ProfileIdc,
            int LevelIdc,
            uint MaxNumRefFrames,
            int VuiFlagBitOffset,
            bool VuiPresent,
            int BitstreamRestrictionFlagBitOffset,
            bool BitstreamRestrictionPresent,
            bool MotionVectorsOverPicBoundaries,
            uint MaxBytesPerPicDenom,
            uint MaxBitsPerMbDenom,
            uint Log2MaxMvLengthHorizontal,
            uint Log2MaxMvLengthVertical,
            uint MaxNumReorderFrames,
            uint MaxDecFrameBuffering);

        private static bool TryPatchSpsNal(ReadOnlySpan<byte> originalNal, out SpsPatchSummary summary)
        {
            summary = default;
            if (originalNal.Length < 4 || (originalNal[0] & 0x1F) != 7)
            {
                return false;
            }

            var rbsp = UnescapeRbsp(originalNal.Slice(1));
            if (!TryParseSpsRbsp(rbsp, out var parsed))
            {
                return false;
            }

            var targetBuffering = Math.Max(1u, parsed.MaxNumRefFrames);
            if (parsed.VuiPresent
                && parsed.BitstreamRestrictionPresent
                && parsed.MaxNumReorderFrames == 0
                && parsed.MaxDecFrameBuffering <= targetBuffering)
            {
                summary = new SpsPatchSummary(
                    Valid: true,
                    WasModified: false,
                    parsed.ProfileIdc,
                    parsed.LevelIdc,
                    parsed.MaxNumRefFrames,
                    parsed.VuiPresent,
                    parsed.BitstreamRestrictionPresent,
                    (int)parsed.MaxNumReorderFrames,
                    (int)parsed.MaxDecFrameBuffering,
                    targetBuffering,
                    originalNal.ToArray());
                return true;
            }

            var writer = new BitWriter(rbsp.Length + 8);
            if (!parsed.VuiPresent)
            {
                writer.WriteBitsFrom(rbsp, 0, parsed.VuiFlagBitOffset);
                writer.WriteBit(1); // vui_parameters_present_flag
                writer.WriteBit(0); // aspect_ratio_info_present_flag
                writer.WriteBit(0); // overscan_info_present_flag
                writer.WriteBit(0); // video_signal_type_present_flag
                writer.WriteBit(0); // chroma_loc_info_present_flag
                writer.WriteBit(0); // timing_info_present_flag
                writer.WriteBit(0); // nal_hrd_parameters_present_flag
                writer.WriteBit(0); // vcl_hrd_parameters_present_flag
                writer.WriteBit(0); // pic_struct_present_flag
                writer.WriteBit(1); // bitstream_restriction_flag
                writer.WriteBit(1); // motion_vectors_over_pic_boundaries_flag
                writer.WriteUe(0);  // max_bytes_per_pic_denom
                writer.WriteUe(0);  // max_bits_per_mb_denom
                writer.WriteUe(16); // log2_max_mv_length_horizontal
                writer.WriteUe(16); // log2_max_mv_length_vertical
                writer.WriteUe(0);  // max_num_reorder_frames
                writer.WriteUe(targetBuffering); // max_dec_frame_buffering
            }
            else
            {
                writer.WriteBitsFrom(rbsp, 0, parsed.BitstreamRestrictionFlagBitOffset);
                writer.WriteBit(1); // bitstream_restriction_flag
                if (parsed.BitstreamRestrictionPresent)
                {
                    writer.WriteBit(parsed.MotionVectorsOverPicBoundaries ? 1 : 0);
                    writer.WriteUe(parsed.MaxBytesPerPicDenom);
                    writer.WriteUe(parsed.MaxBitsPerMbDenom);
                    writer.WriteUe(parsed.Log2MaxMvLengthHorizontal);
                    writer.WriteUe(parsed.Log2MaxMvLengthVertical);
                }
                else
                {
                    writer.WriteBit(1);
                    writer.WriteUe(0);
                    writer.WriteUe(0);
                    writer.WriteUe(16);
                    writer.WriteUe(16);
                }

                writer.WriteUe(0); // max_num_reorder_frames
                writer.WriteUe(targetBuffering); // max_dec_frame_buffering
            }

            writer.WriteRbspTrailingBits();
            var patchedRbsp = writer.ToArray();
            if (!TryParseSpsRbsp(patchedRbsp, out var verified)
                || verified.ProfileIdc != parsed.ProfileIdc
                || verified.LevelIdc != parsed.LevelIdc
                || verified.MaxNumRefFrames != parsed.MaxNumRefFrames
                || !verified.VuiPresent
                || !verified.BitstreamRestrictionPresent
                || verified.MaxNumReorderFrames != 0
                || verified.MaxDecFrameBuffering != targetBuffering)
            {
                return false;
            }

            var patchedNal = EscapeRbspWithHeader(originalNal[0], patchedRbsp);
            summary = new SpsPatchSummary(
                Valid: true,
                WasModified: true,
                parsed.ProfileIdc,
                parsed.LevelIdc,
                parsed.MaxNumRefFrames,
                parsed.VuiPresent,
                parsed.BitstreamRestrictionPresent,
                parsed.BitstreamRestrictionPresent ? (int)parsed.MaxNumReorderFrames : -1,
                parsed.BitstreamRestrictionPresent ? (int)parsed.MaxDecFrameBuffering : -1,
                targetBuffering,
                patchedNal);
            return true;
        }

        private static bool TryParseSpsRbsp(byte[] rbsp, out SpsParsedInfo info)
        {
            info = default;
            try
            {
                var reader = new BitReader(rbsp);
                var profileIdc = (int)reader.ReadBits(8);
                _ = reader.ReadBits(8); // constraint flags + reserved
                var levelIdc = (int)reader.ReadBits(8);
                _ = reader.ReadUe(); // seq_parameter_set_id

                if (IsHighProfile(profileIdc))
                {
                    var chromaFormatIdc = reader.ReadUe();
                    if (chromaFormatIdc == 3)
                    {
                        _ = reader.ReadBit(); // separate_colour_plane_flag
                    }

                    _ = reader.ReadUe(); // bit_depth_luma_minus8
                    _ = reader.ReadUe(); // bit_depth_chroma_minus8
                    _ = reader.ReadBit(); // qpprime_y_zero_transform_bypass_flag
                    var seqScalingMatrixPresent = reader.ReadBit() == 1;
                    if (seqScalingMatrixPresent)
                    {
                        var count = chromaFormatIdc != 3 ? 8 : 12;
                        for (var i = 0; i < count; i++)
                        {
                            if (reader.ReadBit() == 1)
                            {
                                SkipScalingList(ref reader, i < 6 ? 16 : 64);
                            }
                        }
                    }
                }

                _ = reader.ReadUe(); // log2_max_frame_num_minus4
                var picOrderCntType = reader.ReadUe();
                if (picOrderCntType == 0)
                {
                    _ = reader.ReadUe(); // log2_max_pic_order_cnt_lsb_minus4
                }
                else if (picOrderCntType == 1)
                {
                    _ = reader.ReadBit(); // delta_pic_order_always_zero_flag
                    _ = reader.ReadSe();  // offset_for_non_ref_pic
                    _ = reader.ReadSe();  // offset_for_top_to_bottom_field
                    var numRefInCycle = reader.ReadUe();
                    if (numRefInCycle > 256)
                    {
                        return false;
                    }

                    for (uint i = 0; i < numRefInCycle; i++)
                    {
                        _ = reader.ReadSe();
                    }
                }

                var maxNumRefFrames = reader.ReadUe();
                _ = reader.ReadBit(); // gaps_in_frame_num_value_allowed_flag
                _ = reader.ReadUe();  // pic_width_in_mbs_minus1
                _ = reader.ReadUe();  // pic_height_in_map_units_minus1
                var frameMbsOnly = reader.ReadBit() == 1;
                if (!frameMbsOnly)
                {
                    _ = reader.ReadBit(); // mb_adaptive_frame_field_flag
                }

                _ = reader.ReadBit(); // direct_8x8_inference_flag
                var frameCropping = reader.ReadBit() == 1;
                if (frameCropping)
                {
                    _ = reader.ReadUe();
                    _ = reader.ReadUe();
                    _ = reader.ReadUe();
                    _ = reader.ReadUe();
                }

                var vuiFlagBitOffset = reader.BitOffset;
                var vuiPresent = reader.ReadBit() == 1;
                var bitstreamRestrictionFlagBitOffset = -1;
                var bitstreamRestrictionPresent = false;
                var mvOverPicBoundaries = true;
                uint maxBytesPerPicDenom = 0;
                uint maxBitsPerMbDenom = 0;
                uint log2MaxMvH = 16;
                uint log2MaxMvV = 16;
                uint maxNumReorderFrames = 0;
                uint maxDecFrameBuffering = 0;

                if (vuiPresent)
                {
                    if (reader.ReadBit() == 1) // aspect_ratio_info_present_flag
                    {
                        var aspectRatioIdc = reader.ReadBits(8);
                        if (aspectRatioIdc == 255)
                        {
                            _ = reader.ReadBits(16);
                            _ = reader.ReadBits(16);
                        }
                    }

                    if (reader.ReadBit() == 1) // overscan_info_present_flag
                    {
                        _ = reader.ReadBit();
                    }

                    if (reader.ReadBit() == 1) // video_signal_type_present_flag
                    {
                        _ = reader.ReadBits(3);
                        _ = reader.ReadBit();
                        if (reader.ReadBit() == 1) // colour_description_present_flag
                        {
                            _ = reader.ReadBits(8);
                            _ = reader.ReadBits(8);
                            _ = reader.ReadBits(8);
                        }
                    }

                    if (reader.ReadBit() == 1) // chroma_loc_info_present_flag
                    {
                        _ = reader.ReadUe();
                        _ = reader.ReadUe();
                    }

                    if (reader.ReadBit() == 1) // timing_info_present_flag
                    {
                        _ = reader.ReadBits(32);
                        _ = reader.ReadBits(32);
                        _ = reader.ReadBit();
                    }

                    var nalHrdPresent = reader.ReadBit() == 1;
                    if (nalHrdPresent)
                    {
                        SkipHrdParameters(ref reader);
                    }

                    var vclHrdPresent = reader.ReadBit() == 1;
                    if (vclHrdPresent)
                    {
                        SkipHrdParameters(ref reader);
                    }

                    if (nalHrdPresent || vclHrdPresent)
                    {
                        _ = reader.ReadBit(); // low_delay_hrd_flag
                    }

                    _ = reader.ReadBit(); // pic_struct_present_flag

                    bitstreamRestrictionFlagBitOffset = reader.BitOffset;
                    bitstreamRestrictionPresent = reader.ReadBit() == 1;
                    if (bitstreamRestrictionPresent)
                    {
                        mvOverPicBoundaries = reader.ReadBit() == 1;
                        maxBytesPerPicDenom = reader.ReadUe();
                        maxBitsPerMbDenom = reader.ReadUe();
                        log2MaxMvH = reader.ReadUe();
                        log2MaxMvV = reader.ReadUe();
                        maxNumReorderFrames = reader.ReadUe();
                        maxDecFrameBuffering = reader.ReadUe();
                    }
                }

                info = new SpsParsedInfo(
                    profileIdc,
                    levelIdc,
                    maxNumRefFrames,
                    vuiFlagBitOffset,
                    vuiPresent,
                    bitstreamRestrictionFlagBitOffset,
                    bitstreamRestrictionPresent,
                    mvOverPicBoundaries,
                    maxBytesPerPicDenom,
                    maxBitsPerMbDenom,
                    log2MaxMvH,
                    log2MaxMvV,
                    maxNumReorderFrames,
                    maxDecFrameBuffering);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsHighProfile(int profileIdc)
        {
            return profileIdc is 100 or 110 or 122 or 244 or 44 or 83 or 86 or 118 or 128 or 138 or 139 or 134 or 135;
        }

        private static void SkipScalingList(ref BitReader reader, int sizeOfScalingList)
        {
            var lastScale = 8;
            var nextScale = 8;
            for (var j = 0; j < sizeOfScalingList; j++)
            {
                if (nextScale != 0)
                {
                    var deltaScale = reader.ReadSe();
                    nextScale = (lastScale + deltaScale + 256) % 256;
                }

                lastScale = nextScale == 0 ? lastScale : nextScale;
            }
        }

        private static void SkipHrdParameters(ref BitReader reader)
        {
            var cpbCntMinus1 = reader.ReadUe();
            if (cpbCntMinus1 > 32)
            {
                throw new InvalidOperationException("Invalid cpb_cnt_minus1");
            }

            _ = reader.ReadBits(4); // bit_rate_scale
            _ = reader.ReadBits(4); // cpb_size_scale
            for (uint i = 0; i <= cpbCntMinus1; i++)
            {
                _ = reader.ReadUe(); // bit_rate_value_minus1
                _ = reader.ReadUe(); // cpb_size_value_minus1
                _ = reader.ReadBit(); // cbr_flag
            }

            _ = reader.ReadBits(5); // initial_cpb_removal_delay_length_minus1
            _ = reader.ReadBits(5); // cpb_removal_delay_length_minus1
            _ = reader.ReadBits(5); // dpb_output_delay_length_minus1
            _ = reader.ReadBits(5); // time_offset_length
        }

        private static int FindStartCode(byte[] data, int offset, out int startCodeLength)
        {
            for (var i = offset; i <= data.Length - 3; i++)
            {
                if (data[i] == 0 && data[i + 1] == 0)
                {
                    if (data[i + 2] == 1)
                    {
                        startCodeLength = 3;
                        return i;
                    }

                    if (i + 3 < data.Length && data[i + 2] == 0 && data[i + 3] == 1)
                    {
                        startCodeLength = 4;
                        return i;
                    }
                }
            }

            startCodeLength = 0;
            return -1;
        }

        private static byte[] UnescapeRbsp(ReadOnlySpan<byte> data)
        {
            var rbsp = new List<byte>(data.Length);
            var zeros = 0;
            for (var i = 0; i < data.Length; i++)
            {
                var b = data[i];
                if (zeros == 2 && b == 0x03 && i + 1 < data.Length && data[i + 1] <= 0x03)
                {
                    zeros = 0;
                    continue;
                }

                rbsp.Add(b);
                zeros = b == 0x00 ? zeros + 1 : 0;
            }

            return rbsp.ToArray();
        }

        private static byte[] EscapeRbspWithHeader(byte nalHeader, ReadOnlySpan<byte> rbsp)
        {
            var ebsp = new List<byte>(rbsp.Length + 4) { nalHeader };
            var zeros = 0;
            for (var i = 0; i < rbsp.Length; i++)
            {
                var b = rbsp[i];
                if (zeros == 2 && b <= 0x03)
                {
                    ebsp.Add(0x03);
                    zeros = 0;
                }

                ebsp.Add(b);
                zeros = b == 0x00 ? zeros + 1 : 0;
            }

            return ebsp.ToArray();
        }

        private struct BitReader
        {
            private readonly byte[] _data;
            private readonly int _totalBits;

            public BitReader(byte[] data)
            {
                _data = data;
                _totalBits = data.Length * 8;
                BitOffset = 0;
            }

            public int BitOffset { get; private set; }

            public int ReadBit()
            {
                if (BitOffset >= _totalBits)
                {
                    throw new InvalidOperationException("Unexpected end of SPS bitstream.");
                }

                var byteIndex = BitOffset >> 3;
                var bitIndex = 7 - (BitOffset & 7);
                BitOffset += 1;
                return (_data[byteIndex] >> bitIndex) & 1;
            }

            public uint ReadBits(int count)
            {
                uint value = 0;
                for (var i = 0; i < count; i++)
                {
                    value = (value << 1) | (uint)ReadBit();
                }

                return value;
            }

            public uint ReadUe()
            {
                var leadingZeros = 0;
                while (ReadBit() == 0)
                {
                    leadingZeros += 1;
                    if (leadingZeros > 31)
                    {
                        throw new InvalidOperationException("Invalid Exp-Golomb code.");
                    }
                }

                if (leadingZeros == 0)
                {
                    return 0;
                }

                return ((1u << leadingZeros) - 1u) + ReadBits(leadingZeros);
            }

            public int ReadSe()
            {
                var codeNum = ReadUe();
                return (codeNum & 1u) != 0
                    ? (int)((codeNum + 1u) >> 1)
                    : -(int)(codeNum >> 1);
            }
        }

        private sealed class BitWriter
        {
            private readonly List<byte> _bytes;
            private byte _currentByte;
            private int _bitCount;

            public BitWriter(int capacityBytes)
            {
                _bytes = new List<byte>(capacityBytes);
            }

            public void WriteBit(int bit)
            {
                _currentByte = (byte)((_currentByte << 1) | (bit & 1));
                _bitCount += 1;
                if (_bitCount == 8)
                {
                    _bytes.Add(_currentByte);
                    _currentByte = 0;
                    _bitCount = 0;
                }
            }

            public void WriteBits(uint value, int count)
            {
                for (var i = count - 1; i >= 0; i--)
                {
                    WriteBit((int)((value >> i) & 1u));
                }
            }

            public void WriteBitsFrom(byte[] source, int startBit, int bitLength)
            {
                for (var i = 0; i < bitLength; i++)
                {
                    var pos = startBit + i;
                    var bit = (source[pos >> 3] >> (7 - (pos & 7))) & 1;
                    WriteBit(bit);
                }
            }

            public void WriteUe(uint value)
            {
                var codeNum = value + 1u;
                var bits = 0;
                var temp = codeNum;
                while (temp > 0)
                {
                    bits += 1;
                    temp >>= 1;
                }

                var leadingZeros = bits - 1;
                for (var i = 0; i < leadingZeros; i++)
                {
                    WriteBit(0);
                }

                WriteBits(codeNum, bits);
            }

            public void WriteRbspTrailingBits()
            {
                WriteBit(1);
                while (_bitCount != 0)
                {
                    WriteBit(0);
                }
            }

            public byte[] ToArray()
            {
                if (_bitCount != 0)
                {
                    _bytes.Add((byte)(_currentByte << (8 - _bitCount)));
                }

                return _bytes.ToArray();
            }
        }
    }
}
