'use client';

import Image from 'next/image';
import { useEffect, useState } from 'react';

type IconName = 'display' | 'audio' | 'camera' | 'cursor' | 'video' | 'wifi' | 'usb' | 'arrow' | 'download' | 'menu' | 'close' | 'check' | 'chevron' | 'windows' | 'android' | 'settings' | 'pulse' | 'shield' | 'route';

function Icon({ name, size = 24 }: { name: IconName; size?: number }) {
  const common = { width: size, height: size, viewBox: '0 0 24 24', fill: 'none', stroke: 'currentColor', strokeWidth: 1.7, strokeLinecap: 'round' as const, strokeLinejoin: 'round' as const, 'aria-hidden': true };
  const paths: Record<IconName, React.ReactNode> = {
    display: <><rect x="3" y="4" width="18" height="13" rx="1.5" /><path d="M8 21h8M12 17v4" /></>,
    audio: <><path d="M4 10v4h3l4 3V7l-4 3H4Z" /><path d="M16 9.5a4.5 4.5 0 0 1 0 5M18.5 7a8 8 0 0 1 0 10" /></>,
    camera: <><path d="M4 8.5h3l1.5-2h7L17 8.5h3A1.5 1.5 0 0 1 21.5 10v8A1.5 1.5 0 0 1 20 19.5H4A1.5 1.5 0 0 1 2.5 18v-8A1.5 1.5 0 0 1 4 8.5Z" /><circle cx="12" cy="14" r="3.2" /></>,
    cursor: <><path d="m5 3 14 10-6.2 1.2-2.3 6.3L5 3Z" /><path d="m13.5 14.5 3.5 4" /></>,
    video: <><rect x="3" y="6" width="13" height="12" rx="1.5" /><path d="m16 10 5-3v10l-5-3" /></>,
    wifi: <><path d="M3 9.5a14.2 14.2 0 0 1 18 0M6.3 13a9.2 9.2 0 0 1 11.4 0M9.7 16.5a4.5 4.5 0 0 1 4.6 0" /><circle cx="12" cy="20" r=".7" fill="currentColor" stroke="none" /></>,
    usb: <><path d="M12 3v14M12 3l-2 2M12 3l2 2M12 10H7l-2 2v3M12 7h5l2 2v2" /><circle cx="5" cy="17" r="2" /><rect x="17" y="11" width="4" height="4" rx=".6" /><path d="M12 17v3" /><path d="m10 20 2 2 2-2" /></>,
    arrow: <><path d="M5 12h13M13 6l6 6-6 6" /></>,
    download: <><path d="M12 3v11M8 10l4 4 4-4M5 19h14" /></>,
    menu: <><path d="M4 7h16M4 12h16M4 17h16" /></>,
    close: <><path d="m6 6 12 12M18 6 6 18" /></>,
    check: <><path d="m5 12 4 4L19 6" /></>,
    chevron: <><path d="m8 10 4 4 4-4" /></>,
    windows: <><path d="m3 5 8-1v8H3V5Zm10-1 8-1v9h-8V4ZM3 14h8v8l-8-1v-7Zm10 0h8v9l-8-1v-8Z" fill="currentColor" stroke="none" /></>,
    android: <><path d="M7 9h10v8.5A2.5 2.5 0 0 1 14.5 20h-5A2.5 2.5 0 0 1 7 17.5V9Z" /><path d="M9 7a3.5 3.5 0 0 1 6 0M6 10v5M18 10v5M9 4l-1.5-2M15 4l1.5-2" /><circle cx="10" cy="11" r=".55" fill="currentColor" stroke="none" /><circle cx="14" cy="11" r=".55" fill="currentColor" stroke="none" /></>,
    settings: <><circle cx="12" cy="12" r="3" /><path d="M19.4 15a1.6 1.6 0 0 0 .3 1.8l.1.1-1.6 1.6-.1-.1a1.6 1.6 0 0 0-1.8-.3 1.6 1.6 0 0 0-1 1.5v.2h-2.3v-.2a1.6 1.6 0 0 0-1-1.5 1.6 1.6 0 0 0-1.8.3l-.1.1-1.6-1.6.1-.1A1.6 1.6 0 0 0 7 15a1.6 1.6 0 0 0-1.5-1H5.3v-2.3h.2A1.6 1.6 0 0 0 7 10.2a1.6 1.6 0 0 0-.3-1.8l-.1-.1 1.6-1.6.1.1a1.6 1.6 0 0 0 1.8.3 1.6 1.6 0 0 0 1-1.5v-.2h2.3v.2a1.6 1.6 0 0 0 1 1.5 1.6 1.6 0 0 0 1.8-.3l.1-.1 1.6 1.6-.1.1a1.6 1.6 0 0 0-.3 1.8 1.6 1.6 0 0 0 1.5 1h.2V14h-.2a1.6 1.6 0 0 0-1.5 1Z" /></>,
    pulse: <><path d="M3 12h4l2-6 4 12 2-6h6" /></>,
    shield: <><path d="M12 3 5 6v5c0 4.5 2.7 7.6 7 10 4.3-2.4 7-5.5 7-10V6l-7-3Z" /><path d="m9 12 2 2 4-4" /></>,
    route: <><circle cx="5" cy="6" r="2" /><circle cx="19" cy="18" r="2" /><path d="M7 6h4a4 4 0 0 1 4 4v4a4 4 0 0 0 4 4" /></>,
  };
  return <svg {...common}>{paths[name]}</svg>;
}

const releaseUrl = 'https://github.com/naledao/SideDock/releases/download/build-132-1301f63';
const downloads = {
  windows: `${releaseUrl}/SideDock.Host.App.exe`,
  android: `${releaseUrl}/SideDock.Android.Release.apk`,
};

const gallery = [
  { id: 'overview', label: '总览', title: '把连接状态放在一张桌面上', copy: 'WinUI 3 控制中心把设备、服务、画面和链路集中在一个可读的工作台里。', src: '/images/host-overview.png', alt: 'SideDock Host 总览界面概念图' },
  { id: 'display', label: '副屏', title: '从分辨率到显示拓扑，都能看见', copy: '选择扩展、镜像或仅副屏模式，并在 720p、1080p、2K 预设之间切换。', src: '/images/host-display.png', alt: 'SideDock Host 虚拟显示器界面' },
  { id: 'connection', label: '连接', title: 'USB 或可信局域网，按场景连接', copy: 'USB 使用 ADB reverse；局域网支持发现、手动 IP、六位配对码和断线重连。', src: '/images/host-connection.png', alt: 'SideDock Host 连接与配对界面' },
  { id: 'audio', label: '音频', title: '双向音频保持可选', copy: '把 Windows 输出送到 Android，也能把 Android 麦克风送回 Windows；需要额外音频端点。', src: '/images/host-audio.png', alt: 'SideDock Host 音频设置界面' },
  { id: 'camera', label: '摄像头', title: '让 Android 摄像头成为 Windows 输入', copy: 'Camera2 + H.264 上行，Windows 11 可注册 SideDock Camera；能力依赖系统版本和设备。', src: '/images/host-camera.png', alt: 'SideDock Host 摄像头界面' },
  { id: 'diagnostics', label: '诊断', title: '链路发生什么，一直有迹可循', copy: '查看 capture、encode、decode、render、丢帧、重连和音频/摄像头状态。', src: '/images/host-diagnostics.png', alt: 'SideDock Host 诊断界面' },
];

const featureRows = [
  { icon: 'display' as IconName, title: '扩展显示', detail: '一个 IddCx 虚拟显示器，支持 1280×720、1920×1080、2560×1440 与 30/60/120 Hz 模式。' },
  { icon: 'audio' as IconName, title: '双向音频', detail: 'Windows 输出到 Android，Android 麦克风回到 Windows；PCM S16LE 48 kHz。' },
  { icon: 'camera' as IconName, title: 'Android 摄像头上行', detail: 'Camera2 + MediaCodec AVC/H.264，Windows 11 可使用 SideDock Camera。' },
  { icon: 'cursor' as IconName, title: '输入转发', detail: '键盘、鼠标与触控板事件可以从 Android 端回传到 Windows。' },
  { icon: 'pulse' as IconName, title: '可观测链路', detail: '诊断页与 Android 覆盖层显示吞吐、延迟、丢帧、重连和通道状态。' },
];

function DownloadButton({ platform, compact = false }: { platform: 'windows' | 'android'; compact?: boolean }) {
  const isWindows = platform === 'windows';
  return (
    <a className={`download-button ${compact ? 'download-button--compact' : ''} ${isWindows ? 'download-button--dark' : ''}`} href={isWindows ? downloads.windows : downloads.android} download={isWindows ? 'SideDock.Host.App.exe' : 'SideDock.Android.Release.apk'}>
      <span className="download-button__icon"><Icon name={isWindows ? 'windows' : 'android'} size={compact ? 21 : 26} /></span>
      <span className="download-button__copy"><strong>下载 {isWindows ? 'Windows 端' : 'Android 端'}</strong><small>{isWindows ? 'Windows 10 / 11 · x64' : 'Android 8.0 及以上'}</small></span>
      <Icon name="download" size={19} />
    </a>
  );
}

function ConnectionDiagram({ mode }: { mode: 'usb' | 'lan' }) {
  return (
    <div className="connection-diagram" aria-label={mode === 'usb' ? 'Windows 电脑通过 USB 连接 Android 平板' : 'Windows 电脑通过本地网络连接 Android 平板'}>
      <div className="diagram-device"><Icon name="display" size={32} /><span>Windows 电脑</span></div>
      <div className="diagram-link"><Icon name={mode === 'usb' ? 'usb' : 'wifi'} size={29} /><span>{mode === 'usb' ? 'ADB reverse' : '同一可信局域网'}</span></div>
      <div className="diagram-device"><Icon name="display" size={32} /><span>Android 平板</span></div>
    </div>
  );
}

export default function HomePage() {
  const [menuOpen, setMenuOpen] = useState(false);
  const [connectionMode, setConnectionMode] = useState<'usb' | 'lan'>('usb');
  const [activeGallery, setActiveGallery] = useState('overview');
  const activeItem = gallery.find((item) => item.id === activeGallery) ?? gallery[0];

  useEffect(() => {
    const nodes = Array.from(document.querySelectorAll<HTMLElement>('[data-reveal]'));
    if (!('IntersectionObserver' in window)) {
      nodes.forEach((node) => node.classList.add('is-visible'));
      return;
    }
    const observer = new IntersectionObserver((entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add('is-visible');
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.12 });
    nodes.forEach((node) => observer.observe(node));
    return () => observer.disconnect();
  }, []);

  return (
    <main className="site-shell">
      <nav className={`top-rail ${menuOpen ? 'top-rail--open' : ''}`} aria-label="主导航">
        <a className="brand" href="#top" onClick={() => setMenuOpen(false)}><Image className="brand-mark" src="/images/sidedock-icon.png" alt="" width={25} height={25} /><span>SideDock</span></a>
        <button className="mobile-menu" aria-label={menuOpen ? '关闭导航' : '打开导航'} aria-expanded={menuOpen} onClick={() => setMenuOpen((value) => !value)}><Icon name={menuOpen ? 'close' : 'menu'} size={22} /></button>
        <div className="nav-links">
          <a href="#features" onClick={() => setMenuOpen(false)}>功能</a>
          <a href="#connections" onClick={() => setMenuOpen(false)}>使用方式</a>
          <a href="#console" onClick={() => setMenuOpen(false)}>控制台</a>
          <a href="#notes" onClick={() => setMenuOpen(false)}>限制</a>
        </div>
        <a className="rail-download" href="#download">下载 <Icon name="arrow" size={16} /></a>
      </nav>

      <section id="top" className="hero-paper" data-reveal>
        <div className="hero-copy">
          <p className="eyebrow">ANDROID 变身 WINDOWS 的第二块屏幕</p>
          <h1>把闲置的 Android 平板，变成高效的 Windows 扩展屏。</h1>
          <p className="hero-lede">SideDock 通过 USB 有线或可信的本地网络，把 Android 平板接入 Windows。扩展显示之外，还支持可选的双向音频、Android 摄像头上行与输入转发。</p>
          <div className="hero-downloads" id="download">
            <DownloadButton platform="windows" />
            <DownloadButton platform="android" />
          </div>
          <p className="hero-note">同一局域网或 USB 连接 · 本地配对 · 实验性原型</p>
        </div>

        <div className="workspace-plate">
          <Image src="/images/hero-workspace.png" alt="Windows 笔记本通过 USB 连接 Android 平板的工作桌面" fill priority sizes="(max-width: 900px) 100vw, 42vw" />
          <div className="workspace-caption"><span>SideDock / ILLUSTRATIVE SCENE</span><span>01 — 03</span></div>
        </div>

        <aside className="hero-index" aria-label="连接方式索引">
          <article className="index-entry">
            <div className="index-number">1</div><div><p className="index-kicker">USB</p><h2>有线连接</h2><p>通过一根数据线建立稳定链路，适合固定桌面和开发调试。</p></div>
            <ConnectionDiagram mode="usb" />
          </article>
          <article className="index-entry">
            <div className="index-number">2</div><div><p className="index-kicker">LAN</p><h2>本地网络连接</h2><p>在同一可信局域网内发现、配对，适合更灵活的移动场景。</p></div>
            <ConnectionDiagram mode="lan" />
          </article>
          <article className="index-entry">
            <div className="index-number">3</div><div><p className="index-kicker">MEDIA</p><h2>可选的双向媒体能力</h2><p>双向音频、Android 摄像头上行、输入转发和 Windows 11 虚拟摄像头。</p></div>
          </article>
        </aside>
      </section>

      <section id="features" className="feature-index section-rule" data-reveal>
        <div className="section-heading"><p className="eyebrow">01 — KEY FEATURES</p><h2>一块平板，带来更多能力</h2><p>不只是第二屏。SideDock 把 Android 设备放进你的 Windows 工作流。</p></div>
        <div className="feature-list">
          {featureRows.map((row) => <article className="feature-row" key={row.title}><span className="feature-icon"><Icon name={row.icon} size={28} /></span><h3>{row.title}</h3><p>{row.detail}</p><span className="feature-arrow"><Icon name="arrow" size={18} /></span></article>)}
        </div>
      </section>

      <section id="connections" className="connection-section section-rule" data-reveal>
        <div className="section-heading section-heading--split"><div><p className="eyebrow">02 — CONNECTION PATH</p><h2>选择适合你桌面的连接方式</h2></div><p>两端都在你的本地环境里。你可以先用 USB 建立稳定连接，也可以切到可信局域网。</p></div>
        <div className="connection-layout">
          <div className="connection-tabs" role="tablist" aria-label="连接方式">
            <button className={connectionMode === 'usb' ? 'is-active' : ''} onClick={() => setConnectionMode('usb')} role="tab" aria-selected={connectionMode === 'usb'}><span>01</span><strong>USB 有线</strong><small>ADB reverse · 固定桌面</small></button>
            <button className={connectionMode === 'lan' ? 'is-active' : ''} onClick={() => setConnectionMode('lan')} role="tab" aria-selected={connectionMode === 'lan'}><span>02</span><strong>可信局域网</strong><small>发现 / 配对 / 重连</small></button>
          </div>
          <div className="connection-detail" key={connectionMode}>
            <div className="connection-detail__head"><span className="signal-dot" />{connectionMode === 'usb' ? 'USB LINK / READY TO MAP' : 'LAN LINK / PAIRING REQUIRED'}</div>
            <h3>{connectionMode === 'usb' ? '一根线，把副屏带到桌边' : '同一网络，保持更自由的距离'}</h3>
            <p>{connectionMode === 'usb' ? 'USB 模式使用 ADB reverse 打通控制、视频、音频和摄像头通道。适合固定工位、开发调试和不希望依赖无线环境的场景。' : '局域网模式支持 UDP 自动发现、手动 IP、六位配对码、TLS 证书指纹校验和后续自动重连。网络需要是可信的 Private LAN。'}</p>
            <div className="connection-detail__facts"><span><Icon name={connectionMode === 'usb' ? 'shield' : 'wifi'} size={19} />{connectionMode === 'usb' ? '授权的本地隧道' : 'TLS + 证书固定'}</span><span><Icon name="route" size={19} />{connectionMode === 'usb' ? '端口 27183—27186' : 'UDP 27182 发现'}</span></div>
          </div>
        </div>
      </section>

      <section id="console" className="console-section section-rule" data-reveal>
        <div className="section-heading section-heading--split"><div><p className="eyebrow">03 — CONTROL CENTER</p><h2>真实的控制台，真实的状态</h2></div></div>
        <div className="console-tabs" role="tablist" aria-label="控制台页面"><div className="console-tabs__rail">{gallery.map((item) => <button key={item.id} className={activeGallery === item.id ? 'is-active' : ''} onClick={() => setActiveGallery(item.id)} role="tab" aria-selected={activeGallery === item.id}>{item.label}</button>)}</div><span className="console-tabs__counter">{String(gallery.findIndex((item) => item.id === activeGallery) + 1).padStart(2, '0')} / {String(gallery.length).padStart(2, '0')}</span></div>
        <div className="console-showcase">
          <div className="console-image"><Image src={activeItem.src} alt={activeItem.alt} width={1536} height={1024} sizes="(max-width: 900px) 100vw, 72vw" /></div>
          <div className="console-copy"><p className="eyebrow">SIDE DOCK HOST / {activeItem.label.toUpperCase()}</p><h3>{activeItem.title}</h3><p>{activeItem.copy}</p><a href="https://github.com/naledao/SideDock" target="_blank" rel="noreferrer" className="text-link">查看 GitHub 项目 <Icon name="arrow" size={18} /></a></div>
        </div>
      </section>

      <section className="proof-section" data-reveal>
        <div className="proof-image"><Image src="/images/android-controls.png" alt="SideDock Android 客户端控制界面概念图" width={1286} height={1223} sizes="(max-width: 900px) 100vw, 38vw" /></div>
        <div className="proof-copy"><p className="eyebrow">04 — TWO ENDPOINTS</p><h2>Windows 负责主机，Android 负责移动。</h2><p>两端各自做擅长的事：Windows 捕获、编码、管理显示与设备；Android 解码、渲染，并把键鼠和可选媒体能力接回来。</p><div className="proof-points"><span><Icon name="check" size={18} />不依赖云端中转</span><span><Icon name="check" size={18} />支持 USB 或可信局域网</span><span><Icon name="check" size={18} />能力按权限与系统版本开启</span></div></div>
      </section>

      <section id="notes" className="notes-section section-rule" data-reveal>
        <div className="section-heading"><p className="eyebrow">05 — READ BEFORE SETUP</p><h2>把限制写在下载之前</h2><p>SideDock 仍是面向本地实验和开发验证的原型。下面这些条件会直接影响你的体验。</p></div>
        <div className="notes-grid"><article><h3>你需要准备</h3><ul><li>Windows 10 build 19041+ 或 Windows 11，Android 8.0 / API 26+。</li><li>USB 模式需要数据线、USB 调试和 ADB 授权；局域网模式需要同一可信网络。</li><li>Windows 11 build 22000+ 才支持 SideDock Camera 虚拟摄像头 API。</li><li>2K / 120 Hz 是可选预设，取决于 GPU、编码器、链路、解码器和面板。</li></ul></article><article><h3>当前边界</h3><ul><li>一次面向一个 Android 会话和一个 SideDock 虚拟显示器。</li><li>普通手指触摸不会作为 Windows 触控或多点触控回传。</li><li>Android 麦克风进入普通 Windows 应用通常需要 VB-CABLE 或 Voicemeeter。</li><li>局域网发现依赖 IPv4 广播，可能受访客网络、VLAN 或 AP 隔离影响。</li></ul></article></div>
      </section>

      <section className="download-section" data-reveal>
        <div><p className="eyebrow">READY WHEN YOU ARE</p><h2>让你的下一块屏幕，来自你已经拥有的设备。</h2><p>下载两端，先从 USB 连接开始。需要更自由的距离，再切换到可信局域网。</p></div>
        <div className="download-section__actions"><DownloadButton platform="windows" compact /><DownloadButton platform="android" compact /></div>
      </section>

      <footer className="site-footer"><a className="brand" href="#top"><Image className="brand-mark" src="/images/sidedock-icon.png" alt="" width={25} height={25} /><span>SideDock</span></a><p>把 Android 平板带进 Windows 工作流。</p><div><a href="https://github.com/naledao/SideDock" target="_blank" rel="noreferrer">GitHub</a><a href="#notes">限制与说明</a><a href="#download">下载</a></div></footer>
    </main>
  );
}
