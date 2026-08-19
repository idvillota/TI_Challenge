import type { Metadata } from "next";
import Link from "next/link";
import { Geist, Geist_Mono } from "next/font/google";
import "./globals.css";

const geistSans = Geist({
  variable: "--font-geist-sans",
  subsets: ["latin"],
});

const geistMono = Geist_Mono({
  variable: "--font-geist-mono",
  subsets: ["latin"],
});

export const metadata: Metadata = {
  title: "Job Tracker",
  description: "Track and manage jobs",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body
        className={`${geistSans.variable} ${geistMono.variable} antialiased`}
      >
        <nav className="border-b px-6 py-3">
          <div className="mx-auto flex max-w-6xl gap-4 text-sm font-medium">
            <Link className="text-blue-700 hover:underline" href="/jobs">
              Jobs
            </Link>
            <Link className="text-blue-700 hover:underline" href="/contacts">
              Contacts
            </Link>
          </div>
        </nav>
        {children}
      </body>
    </html>
  );
}
