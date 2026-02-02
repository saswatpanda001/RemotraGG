import Link from "next/link";
import { Gamepad2, Twitter, Instagram, Youtube, MessageCircle } from "lucide-react";
import { Separator } from "@/components/ui/separator";

const footerLinks = {
  marketplace: {
    title: "Marketplace",
    links: [
      { label: "Browse Games", href: "/games" },
      { label: "Top Sellers", href: "/sellers" },
      { label: "New Listings", href: "/marketplace?sort=newest" },
      { label: "Deals", href: "/deals" },
    ],
  },
  sell: {
    title: "Sell",
    links: [
      { label: "Start Selling", href: "/sell" },
      { label: "Seller Guide", href: "/guides/selling" },
      { label: "Fee Calculator", href: "/tools/calculator" },
      { label: "Seller Dashboard", href: "/dashboard" },
    ],
  },
  support: {
    title: "Support",
    links: [
      { label: "Help Center", href: "/help" },
      { label: "Safety Tips", href: "/safety" },
      { label: "Contact Us", href: "/contact" },
      { label: "Report Issue", href: "/report" },
    ],
  },
  legal: {
    title: "Legal",
    links: [
      { label: "Terms of Service", href: "/terms" },
      { label: "Privacy Policy", href: "/privacy" },
      { label: "Cookie Policy", href: "/cookies" },
      { label: "Escrow Agreement", href: "/escrow-terms" },
    ],
  },
};

const socialLinks = [
  { icon: Twitter, href: "https://twitter.com/remotragg", label: "Twitter" },
  { icon: Instagram, href: "https://instagram.com/remotragg", label: "Instagram" },
  { icon: Youtube, href: "https://youtube.com/@remotragg", label: "YouTube" },
  { icon: MessageCircle, href: "https://discord.gg/remotra", label: "Discord" },
];

export function Footer() {
  return (
    <footer className="border-t border-border bg-card">
      <div className="container mx-auto px-4 py-12">
        {/* Main Footer Content */}
        <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-5 gap-8">
          {/* Brand Column */}
          <div className="col-span-2 md:col-span-4 lg:col-span-1">
            <Link href="/" className="flex items-center gap-2 mb-4">
              <div className="h-10 w-10 rounded-xl bg-gradient-to-br from-purple-500 to-cyan-500 flex items-center justify-center">
                <Gamepad2 className="h-6 w-6 text-white" />
              </div>
              <span className="font-gaming text-xl font-bold">
                <span className="gradient-text">REMOTRA</span>
                <span className="text-muted-foreground">.gg</span>
              </span>
            </Link>
            <p className="text-sm text-muted-foreground mb-4">
              Indonesia&apos;s trusted marketplace for game items, accounts, and services.
              Trade with confidence using our secure escrow system.
            </p>
            <div className="flex gap-3">
              {socialLinks.map((social) => (
                <a
                  key={social.label}
                  href={social.href}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="h-9 w-9 flex items-center justify-center rounded-lg bg-muted hover:bg-primary hover:text-primary-foreground transition-colors"
                  aria-label={social.label}
                >
                  <social.icon className="h-4 w-4" />
                </a>
              ))}
            </div>
          </div>

          {/* Link Columns */}
          {Object.entries(footerLinks).map(([key, section]) => (
            <div key={key}>
              <h3 className="font-semibold text-sm mb-4">{section.title}</h3>
              <ul className="space-y-2">
                {section.links.map((link) => (
                  <li key={link.href}>
                    <Link
                      href={link.href}
                      className="text-sm text-muted-foreground hover:text-foreground transition-colors"
                    >
                      {link.label}
                    </Link>
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </div>

        <Separator className="my-8" />

        {/* Bottom Bar */}
        <div className="flex flex-col md:flex-row items-center justify-between gap-4">
          <p className="text-sm text-muted-foreground text-center md:text-left">
            &copy; {new Date().getFullYear()} Remotra.gg. All rights reserved.
          </p>
          <div className="flex items-center gap-4 text-sm text-muted-foreground">
            <span className="flex items-center gap-2">
              <span className="h-2 w-2 rounded-full bg-neon-green animate-pulse" />
              All systems operational
            </span>
            <span>|</span>
            <span>🇮🇩 Made in Indonesia</span>
          </div>
        </div>
      </div>
    </footer>
  );
}
