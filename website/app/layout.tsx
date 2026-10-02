import type { Metadata } from 'next';
import './globals.css';

export const metadata: Metadata = {
  title: 'SideDock — Android 平板，成为 Windows 的第二块屏幕',
  description: '通过 USB 或可信局域网，把 Android 平板接入 Windows。',
};

export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return <html lang="zh-CN"><body>{children}</body></html>;
}
