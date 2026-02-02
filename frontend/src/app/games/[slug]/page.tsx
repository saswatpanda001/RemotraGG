import GameDetailClient from "./game-detail-client";

// Generate static pages for these game slugs
export function generateStaticParams() {
  return [
    { slug: "mobile-legends" },
    { slug: "genshin-impact" },
    { slug: "free-fire" },
    { slug: "pubg-mobile" },
    { slug: "valorant" },
    { slug: "honkai-star-rail" },
    { slug: "apex-legends" },
    { slug: "arena-of-valor" },
    { slug: "brawl-stars" },
    { slug: "black-desert" },
    { slug: "call-of-duty-mobile" },
    { slug: "clash-of-clans" },
    { slug: "clash-royale" },
    { slug: "dota-2" },
    { slug: "fortnite" },
    { slug: "growtopia" },
    { slug: "league-of-legends" },
    { slug: "minecraft" },
    { slug: "roblox" },
    { slug: "steam-wallet" },
    { slug: "wuthering-waves" },
    { slug: "zenless-zone-zero" },
  ];
}

export default function GameDetailPage({ params }: { params: { slug: string } }) {
  return <GameDetailClient slug={params.slug} />;
}
