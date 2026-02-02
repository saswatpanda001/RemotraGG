import type { Metadata } from "next";
import "./globals.css";
import { ThemeProvider } from "@/components/providers/theme-provider";
import { Header } from "@/components/layout/header";
import { Footer } from "@/components/layout/footer";
import { Toaster } from "@/components/ui/sonner";

export const metadata: Metadata = {
  title: {
    default: "Remotra.gg - Game Trading Marketplace",
    template: "%s | Remotra.gg",
  },
  description:
    "Indonesia's trusted marketplace for trading game items, accounts, and services. Secure escrow, instant delivery, and 24/7 support.",
  keywords: [
    "game trading",
    "game marketplace",
    "buy game items",
    "sell game accounts",
    "game currency",
    "Indonesia gaming",
    "escrow trading",
    "Mobile Legends",
    "Free Fire",
    "PUBG Mobile",
    "Genshin Impact",
  ],
  authors: [{ name: "Remotra.gg" }],
  creator: "Remotra.gg",
  openGraph: {
    type: "website",
    locale: "id_ID",
    url: "https://remotra.gg",
    title: "Remotra.gg - Game Trading Marketplace",
    description:
      "Indonesia's trusted marketplace for trading game items, accounts, and services.",
    siteName: "Remotra.gg",
  },
  twitter: {
    card: "summary_large_image",
    title: "Remotra.gg - Game Trading Marketplace",
    description:
      "Indonesia's trusted marketplace for trading game items, accounts, and services.",
    creator: "@remotragg",
  },
  icons: {
    icon: "/favicon.ico",
  },
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="id" suppressHydrationWarning>
      <body className="font-sans antialiased">
        <ThemeProvider
          attribute="class"
          defaultTheme="dark"
          enableSystem
          disableTransitionOnChange
        >
          <div className="relative flex min-h-screen flex-col">
            <Header />
            <main className="flex-1">{children}</main>
            <Footer />
          </div>
          <Toaster position="top-right" richColors />
        </ThemeProvider>
      </body>
    </html>
  );
}
