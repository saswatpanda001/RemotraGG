"use client";

import Link from "next/link";
import Image from "next/image";
import { useState, useEffect, useMemo } from "react";
import {
  Shield,
  Zap,
  Clock,
  Users,
  ArrowRight,
  Star,
  ChevronRight,
  Sparkles,
  ArrowUpRight,
  Play,
  Gamepad2,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";

const featuredGames = [
  {
    id: "1",
    name: "Mobile Legends",
    slug: "mobile-legends",
    image: "/games/mobile-legends.png",
    listingCount: 15420,
  },
  {
    id: "2",
    name: "Genshin Impact",
    slug: "genshin-impact",
    image: "/games/genshin-impact.jpg",
    listingCount: 12350,
  },
  {
    id: "3",
    name: "Free Fire",
    slug: "free-fire",
    image: "/games/free-fire.png",
    listingCount: 9870,
  },
  {
    id: "4",
    name: "PUBG Mobile",
    slug: "pubg-mobile",
    image: "/games/pubg-mobile.jpg",
    listingCount: 8540,
  },
  {
    id: "5",
    name: "Valorant",
    slug: "valorant",
    image: "/games/valorant.jpg",
    listingCount: 7230,
  },
  {
    id: "6",
    name: "Honkai: Star Rail",
    slug: "honkai-star-rail",
    image: "/games/honkai-star-rail.jpg",
    listingCount: 5680,
  },
];

const featuredListings = [
  {
    id: "1",
    title: "Mythic Glory Account + 100 Skins",
    price: 2500000,
    game: "Mobile Legends",
    seller: "ProGamer99",
    rating: 4.9,
    sales: 234,
    badge: "HOT",
    image: "/listings/mlbb-account.svg",
  },
  {
    id: "2",
    title: "AR 58 Account - Raiden + Nahida C2",
    price: 1800000,
    game: "Genshin Impact",
    seller: "GenshinTrade",
    rating: 5.0,
    sales: 189,
    badge: "VERIFIED",
    image: "/listings/genshin-account.svg",
  },
  {
    id: "3",
    title: "Level 80 Bundle + Rare Skins",
    price: 750000,
    game: "Free Fire",
    seller: "FFKing",
    rating: 4.8,
    sales: 456,
    badge: "SALE",
    image: "/listings/ff-bundle.svg",
  },
  {
    id: "4",
    title: "Conqueror Account + M416 Glacier",
    price: 3200000,
    game: "PUBG Mobile",
    seller: "PubgPro",
    rating: 4.7,
    sales: 123,
    badge: "PREMIUM",
    image: "/listings/pubg-account.svg",
  },
];

const features = [
  {
    icon: Shield,
    title: "Secure Escrow",
    description: "Protected until delivery confirmed",
    color: "text-emerald-400",
    bgColor: "bg-emerald-500/10",
  },
  {
    icon: Zap,
    title: "Instant Delivery",
    description: "Auto-delivery in seconds",
    color: "text-cyan-400",
    bgColor: "bg-cyan-500/10",
  },
  {
    icon: Clock,
    title: "24/7 Support",
    description: "Always here to help",
    color: "text-pink-400",
    bgColor: "bg-pink-500/10",
  },
  {
    icon: Users,
    title: "Verified Sellers",
    description: "KYC verified for trust",
    color: "text-violet-400",
    bgColor: "bg-violet-500/10",
  },
];

const stats = [
  { value: "50K+", label: "Listings" },
  { value: "100K+", label: "Gamers" },
  { value: "Rp 10B+", label: "Volume" },
  { value: "99.9%", label: "Success" },
];

const liveTransactions = [
  { buyer: "Aldi***", item: "5000 Diamonds", game: "MLBB", time: "2s ago" },
  { buyer: "Budi***", item: "Starlight Member", game: "MLBB", time: "5s ago" },
  { buyer: "Citra***", item: "Primogems x6480", game: "Genshin", time: "8s ago" },
  { buyer: "Dewi***", item: "Elite Pass", game: "Free Fire", time: "12s ago" },
  { buyer: "Eka***", item: "UC 8100", game: "PUBG", time: "15s ago" },
];

// A-Z Games Browser Data
const ALPHABET = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "L", "M", "N", "O", "P", "R", "S", "T", "U", "V", "W", "Z"];

const allGames: Record<string, Array<{ name: string; slug: string; categories: string[] }>> = {
  A: [
    { name: "Apex Legends", slug: "apex-legends", categories: ["Accounts", "Coins", "Boosting", "Coaching"] },
    { name: "Arena of Valor", slug: "arena-of-valor", categories: ["Accounts", "Vouchers", "Top Up", "Boosting"] },
    { name: "Arknights", slug: "arknights", categories: ["Accounts", "Top Up", "Originium", "Services"] },
  ],
  B: [
    { name: "Brawl Stars", slug: "brawl-stars", categories: ["Accounts", "Gems", "Top Up", "Boosting"] },
    { name: "Black Desert", slug: "black-desert", categories: ["Silver", "Accounts", "Items", "Services"] },
    { name: "Blue Lock Rivals", slug: "blue-lock-rivals", categories: ["Accounts", "Items", "Services"] },
  ],
  C: [
    { name: "Call of Duty: Mobile", slug: "call-of-duty-mobile", categories: ["Accounts", "CP", "Top Up", "Boosting"] },
    { name: "Clash of Clans", slug: "clash-of-clans", categories: ["Accounts", "Gems", "Top Up", "Services"] },
    { name: "Clash Royale", slug: "clash-royale", categories: ["Accounts", "Gems", "Top Up", "Boosting"] },
  ],
  D: [
    { name: "Dota 2", slug: "dota-2", categories: ["Accounts", "Items", "MMR Boost", "Coaching"] },
    { name: "Dragon Ball Legends", slug: "dragon-ball-legends", categories: ["Accounts", "Top Up", "Services"] },
    { name: "Destiny 2", slug: "destiny-2", categories: ["Accounts", "Boosting", "Raids", "Items"] },
  ],
  E: [
    { name: "Escape from Tarkov", slug: "escape-from-tarkov", categories: ["Roubles", "Accounts", "Items", "Raids"] },
    { name: "EA Sports FC", slug: "ea-fc", categories: ["Coins", "Accounts", "Points", "Boosting"] },
  ],
  F: [
    { name: "Free Fire", slug: "free-fire", categories: ["Accounts", "Diamonds", "Top Up", "Boosting"] },
    { name: "Fortnite", slug: "fortnite", categories: ["Accounts", "V-Bucks", "Top Up", "Services"] },
    { name: "FIFA Mobile", slug: "fifa-mobile", categories: ["Coins", "Accounts", "Points", "Services"] },
  ],
  G: [
    { name: "Genshin Impact", slug: "genshin-impact", categories: ["Accounts", "Genesis Crystals", "Top Up", "Boosting"] },
    { name: "Growtopia", slug: "growtopia", categories: ["World Locks", "Accounts", "Items", "Services"] },
    { name: "GTA Online", slug: "gta-online", categories: ["Money", "Accounts", "Services", "Modding"] },
  ],
  H: [
    { name: "Honkai: Star Rail", slug: "honkai-star-rail", categories: ["Accounts", "Top Up", "Services", "Boosting"] },
    { name: "Honkai Impact 3rd", slug: "honkai-impact-3rd", categories: ["Accounts", "B-Chips", "Services"] },
    { name: "Hay Day", slug: "hay-day", categories: ["Accounts", "Diamonds", "Top Up", "Services"] },
  ],
  I: [
    { name: "Identity V", slug: "identity-v", categories: ["Accounts", "Echoes", "Services"] },
    { name: "Infinity Nikki", slug: "infinity-nikki", categories: ["Accounts", "Stellarite", "Top Up", "Services"] },
  ],
  L: [
    { name: "League of Legends", slug: "league-of-legends", categories: ["Accounts", "RP", "Top Up", "Boosting"] },
    { name: "Lords Mobile", slug: "lords-mobile", categories: ["Accounts", "Diamonds", "Top Up", "Services"] },
    { name: "Lost Ark", slug: "lost-ark", categories: ["Gold", "Accounts", "Boosting", "Items"] },
  ],
  M: [
    { name: "Mobile Legends", slug: "mobile-legends", categories: ["Accounts", "Diamonds", "Top Up", "Boosting"] },
    { name: "Minecraft", slug: "minecraft", categories: ["Accounts", "Minecoins", "Items", "Services"] },
    { name: "Marvel Rivals", slug: "marvel-rivals", categories: ["Accounts", "Lattice", "Top Up", "Boosting"] },
  ],
  N: [
    { name: "Naraka: Bladepoint", slug: "naraka-bladepoint", categories: ["Accounts", "Gold", "Boosting"] },
    { name: "Night Crows", slug: "night-crows", categories: ["Diamonds", "Accounts", "Top Up", "Services"] },
  ],
  O: [
    { name: "One Punch Man: World", slug: "one-punch-man", categories: ["Accounts", "World Gold", "Top Up"] },
    { name: "Overwatch 2", slug: "overwatch-2", categories: ["Accounts", "Coins", "Boosting", "Coaching"] },
  ],
  P: [
    { name: "PUBG Mobile", slug: "pubg-mobile", categories: ["Accounts", "UC", "Top Up", "Boosting"] },
    { name: "Pokemon GO", slug: "pokemon-go", categories: ["Accounts", "Pokecoins", "Services"] },
    { name: "Path of Exile 2", slug: "path-of-exile-2", categories: ["Orbs", "Accounts", "Items", "Boosting"] },
  ],
  R: [
    { name: "Roblox", slug: "roblox", categories: ["Robux", "Accounts", "Limiteds", "Top Up"] },
    { name: "Ragnarok M", slug: "ragnarok-m", categories: ["Zeny", "Accounts", "Big Cat Coins", "Items"] },
    { name: "Rise of Kingdoms", slug: "rise-of-kingdoms", categories: ["Accounts", "Gems", "Top Up", "Services"] },
  ],
  S: [
    { name: "Steam Wallet", slug: "steam-wallet", categories: ["Gift Cards", "Top Up", "Region Change"] },
    { name: "Stumble Guys", slug: "stumble-guys", categories: ["Accounts", "Gems", "Top Up", "Boosting"] },
    { name: "Solo Leveling: Arise", slug: "solo-leveling-arise", categories: ["Accounts", "Diamonds", "Top Up"] },
  ],
  T: [
    { name: "Tower of Fantasy", slug: "tower-of-fantasy", categories: ["Accounts", "Tanium", "Top Up", "Services"] },
    { name: "Throne and Liberty", slug: "throne-and-liberty", categories: ["Lucent", "Accounts", "Boosting", "Guilds"] },
  ],
  U: [
    { name: "Undawn", slug: "undawn", categories: ["Gold", "Accounts", "RC", "Services"] },
  ],
  V: [
    { name: "Valorant", slug: "valorant", categories: ["Accounts", "Points", "Top Up", "Boosting"] },
  ],
  W: [
    { name: "Wuthering Waves", slug: "wuthering-waves", categories: ["Accounts", "Lunite", "Top Up", "Services"] },
    { name: "World of Warcraft", slug: "world-of-warcraft", categories: ["Gold", "Accounts", "Boosting", "Raids"] },
    { name: "Warframe", slug: "warframe", categories: ["Platinum", "Accounts", "Items", "Services"] },
  ],
  Z: [
    { name: "Zenless Zone Zero", slug: "zenless-zone-zero", categories: ["Accounts", "Monochromes", "Top Up", "Services"] },
  ],
};

export default function Home() {
  const [activeTransaction, setActiveTransaction] = useState(0);
  const [selectedLetter, setSelectedLetter] = useState<string | null>(null);

  useEffect(() => {
    const interval = setInterval(() => {
      setActiveTransaction((prev) => (prev + 1) % liveTransactions.length);
    }, 3000);
    return () => clearInterval(interval);
  }, []);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID").format(price);
  };

  // Get displayed letters based on selection
  const displayedLetters = useMemo(() => {
    if (selectedLetter) {
      return [selectedLetter];
    }
    return ALPHABET;
  }, [selectedLetter]);

  // Count total games
  const totalGames = useMemo(() => {
    return Object.values(allGames).reduce((acc, games) => acc + games.length, 0);
  }, []);

  return (
    <div className="relative">
      {/* Background */}
      <div className="fixed inset-0 -z-10">
        <div className="absolute inset-0 bg-gradient-to-br from-background via-background to-primary/5" />
        <div className="absolute inset-0 grid-overlay opacity-50" />
        <div className="absolute top-0 left-1/4 w-[500px] h-[500px] bg-primary/15 rounded-full blur-[120px]" />
        <div className="absolute bottom-0 right-1/4 w-[400px] h-[400px] bg-accent/15 rounded-full blur-[120px]" />
      </div>

      {/* Hero Section */}
      <section className="relative pt-8 pb-12 overflow-hidden">
        <div className="container mx-auto px-4 relative">
          <div className="grid lg:grid-cols-2 gap-8 items-center">
            {/* Left: Text Content */}
            <div className="text-center lg:text-left">
              {/* Live Ticker */}
              <div className="flex justify-center lg:justify-start mb-4">
                <div className="glass px-3 py-1.5 rounded-full flex items-center gap-2 text-sm">
                  <span className="relative flex h-2 w-2">
                    <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-emerald-400 opacity-75" />
                    <span className="relative inline-flex rounded-full h-2 w-2 bg-emerald-500" />
                  </span>
                  <span className="text-muted-foreground">
                    <span className="text-foreground font-medium">{liveTransactions[activeTransaction].buyer}</span>
                    {" "}bought{" "}
                    <span className="text-primary">{liveTransactions[activeTransaction].item}</span>
                  </span>
                </div>
              </div>

              <Badge variant="outline" className="mb-4 px-3 py-1 text-xs border-primary/30 bg-primary/5">
                <Sparkles className="w-3 h-3 mr-1.5 text-primary" />
                #1 Gaming Marketplace Indonesia
              </Badge>

              <h1 className="text-3xl md:text-4xl lg:text-5xl font-bold mb-4 tracking-tight">
                Trade Game Items{" "}
                <span className="gradient-text">Safely</span>
              </h1>

              <p className="text-base text-muted-foreground mb-6 max-w-md mx-auto lg:mx-0">
                Jual beli item game dengan sistem escrow. Transaksi aman, seller terverifikasi.
              </p>

              <div className="flex flex-col sm:flex-row gap-3 justify-center lg:justify-start mb-6">
                <Link href="/marketplace">
                  <Button size="lg" className="gap-2 px-6 h-11 rounded-lg">
                    <Play className="h-4 w-4 fill-current" />
                    Explore Marketplace
                  </Button>
                </Link>
                <Link href="/sell">
                  <Button size="lg" variant="outline" className="gap-2 px-6 h-11 rounded-lg border-primary/30">
                    Start Selling
                    <ArrowRight className="h-4 w-4" />
                  </Button>
                </Link>
              </div>

              {/* Stats Row */}
              <div className="flex justify-center lg:justify-start gap-6 md:gap-8">
                {stats.map((stat) => (
                  <div key={stat.label} className="text-center lg:text-left">
                    <div className="text-lg md:text-xl font-bold gradient-text">{stat.value}</div>
                    <div className="text-xs text-muted-foreground">{stat.label}</div>
                  </div>
                ))}
              </div>
            </div>

            {/* Right: Game Cards Collage */}
            <div className="hidden lg:block relative h-[350px]">
              <div className="absolute inset-0 grid grid-cols-3 gap-3 p-4 transform rotate-[-6deg]">
                {featuredGames.map((game, i) => (
                  <div
                    key={game.id}
                    className={`relative rounded-xl overflow-hidden shadow-2xl ${
                      i === 0 ? "row-span-2" : ""
                    } ${i === 3 ? "col-span-2" : ""}`}
                    style={{
                      transform: `translateY(${i % 2 === 0 ? -10 : 10}px)`,
                    }}
                  >
                    <Image
                      src={game.image}
                      alt={game.name}
                      fill
                      className="object-cover"
                    />
                    <div className="absolute inset-0 bg-gradient-to-t from-black/60 via-transparent to-transparent" />
                    <div className="absolute bottom-2 left-2 right-2">
                      <p className="text-white text-xs font-semibold drop-shadow-lg truncate">
                        {game.name}
                      </p>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Featured Games */}
      <section className="py-12">
        <div className="container mx-auto px-4">
          <div className="flex items-center justify-between mb-6">
            <h2 className="text-xl md:text-2xl font-bold">
              Popular <span className="gradient-text">Games</span>
            </h2>
            <Link href="/games">
              <Button variant="ghost" size="sm" className="gap-1 text-primary">
                View All <ChevronRight className="h-4 w-4" />
              </Button>
            </Link>
          </div>

          <div className="grid grid-cols-3 md:grid-cols-6 gap-3">
            {featuredGames.map((game) => (
              <Link key={game.id} href={`/games/${game.slug}`}>
                <Card className="group bg-card/50 border-border/50 hover:border-primary/50 transition-all duration-300 hover:-translate-y-1 overflow-hidden">
                  <CardContent className="p-0">
                    <div className="relative aspect-square">
                      <Image
                        src={game.image}
                        alt={game.name}
                        fill
                        className="object-cover group-hover:scale-105 transition-transform duration-300"
                      />
                    </div>
                    <div className="p-2 text-center">
                      <p className="text-[10px] text-muted-foreground">
                        {(game.listingCount / 1000).toFixed(1)}K items
                      </p>
                    </div>
                  </CardContent>
                </Card>
              </Link>
            ))}
          </div>
        </div>
      </section>

      {/* A-Z Games Browser */}
      <section className="py-12 relative">
        <div className="absolute inset-0 bg-gradient-to-b from-transparent via-primary/[0.02] to-transparent" />
        <div className="container mx-auto px-4 relative">
          {/* Header */}
          <div className="flex items-center justify-between mb-6">
            <div className="flex items-center gap-3">
              <div className="h-6 w-1 bg-gradient-to-b from-primary to-accent rounded-full" />
              <Gamepad2 className="h-5 w-5 text-primary" />
              <h2 className="text-xl md:text-2xl font-bold">
                Browse <span className="gradient-text">Games</span>
              </h2>
              <Badge variant="secondary" className="ml-2 bg-card/50 text-xs">
                {totalGames} games
              </Badge>
            </div>
            <Link href="/games">
              <Button variant="ghost" size="sm" className="gap-1 text-primary">
                View All <ChevronRight className="h-4 w-4" />
              </Button>
            </Link>
          </div>

          {/* A-Z Letter Bar */}
          <div className="bg-card/30 backdrop-blur-sm border border-border/50 rounded-xl p-4 mb-6">
            <div className="flex flex-wrap gap-1.5 justify-center">
              {ALPHABET.map((letter) => {
                const hasGames = allGames[letter]?.length > 0;
                const isSelected = selectedLetter === letter;

                return (
                  <button
                    key={letter}
                    onClick={() => setSelectedLetter(isSelected ? null : letter)}
                    disabled={!hasGames}
                    className={`
                      w-8 h-8 md:w-9 md:h-9 rounded-lg font-bold text-sm transition-all duration-200
                      ${isSelected
                        ? "bg-gradient-to-br from-primary to-pink-500 text-white shadow-lg shadow-primary/30 scale-110 z-10"
                        : hasGames
                          ? "bg-card/50 border border-border/50 text-foreground hover:border-primary/50 hover:bg-primary/10 hover:text-primary"
                          : "bg-muted/20 text-muted-foreground/30 cursor-not-allowed"
                      }
                    `}
                  >
                    {letter}
                  </button>
                );
              })}
            </div>
            {selectedLetter && (
              <div className="flex justify-center mt-3">
                <Badge
                  variant="secondary"
                  className="bg-primary/20 text-primary border border-primary/30 cursor-pointer hover:bg-primary/30 gap-1"
                  onClick={() => setSelectedLetter(null)}
                >
                  Showing: {selectedLetter}
                  <span className="ml-1">×</span>
                </Badge>
              </div>
            )}
          </div>

          {/* Games Grid by Letter */}
          <div className="space-y-6">
            {displayedLetters.map((letter) => {
              const games = allGames[letter];
              if (!games || games.length === 0) return null;

              return (
                <div key={letter} className="relative">
                  {/* Letter Header */}
                  <div className="flex items-center gap-3 mb-3">
                    <div className="w-10 h-10 rounded-lg bg-gradient-to-br from-primary to-pink-500 flex items-center justify-center font-bold text-white text-lg shadow-lg shadow-primary/20">
                      {letter}
                    </div>
                    <div className="h-px flex-1 bg-gradient-to-r from-primary/30 via-border/50 to-transparent" />
                  </div>

                  {/* Games List */}
                  <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
                    {games.map((game) => (
                      <Link
                        key={game.slug}
                        href={`/games/${game.slug}`}
                        className="group flex items-start gap-3 p-3 rounded-lg bg-card/30 border border-border/30 hover:border-primary/50 hover:bg-card/50 transition-all duration-200"
                      >
                        <div className="flex-1 min-w-0">
                          <h3 className="font-medium text-sm group-hover:text-primary transition-colors truncate">
                            {game.name}
                          </h3>
                          <div className="flex flex-wrap gap-1 mt-1.5">
                            {game.categories.slice(0, 4).map((cat) => (
                              <span
                                key={cat}
                                className="text-[10px] px-1.5 py-0.5 rounded bg-muted/50 text-muted-foreground"
                              >
                                {cat}
                              </span>
                            ))}
                          </div>
                        </div>
                        <ChevronRight className="h-4 w-4 text-muted-foreground group-hover:text-primary transition-colors flex-shrink-0 mt-0.5" />
                      </Link>
                    ))}
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      </section>

      {/* Featured Listings */}
      <section className="py-12">
        <div className="container mx-auto px-4">
          <div className="flex items-center justify-between mb-6">
            <div className="flex items-center gap-2">
              <div className="h-6 w-1 bg-gradient-to-b from-primary to-accent rounded-full" />
              <h2 className="text-xl md:text-2xl font-bold">
                Hot <span className="gradient-text">Deals</span>
              </h2>
            </div>
            <Link href="/marketplace?sort=trending">
              <Button variant="ghost" size="sm" className="gap-1 text-primary">
                View All <ArrowUpRight className="h-4 w-4" />
              </Button>
            </Link>
          </div>

          <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
            {featuredListings.map((listing) => (
              <Link key={listing.id} href={`/listing/${listing.id}`}>
                <Card className="group overflow-hidden bg-card/50 border-border/50 hover:border-primary/50 transition-all duration-300 hover:-translate-y-1">
                  <div className="aspect-[4/3] relative overflow-hidden">
                    <Image
                      src={listing.image}
                      alt={listing.title}
                      fill
                      className="object-cover group-hover:scale-105 transition-transform duration-500"
                    />
                    <Badge
                      className={`absolute top-2 left-2 text-[10px] ${
                        listing.badge === "HOT" ? "bg-rose-500" :
                        listing.badge === "VERIFIED" ? "bg-emerald-500" :
                        listing.badge === "SALE" ? "bg-amber-500" :
                        "bg-violet-500"
                      }`}
                    >
                      {listing.badge}
                    </Badge>
                  </div>

                  <CardContent className="p-3">
                    <div className="text-[10px] text-primary font-medium mb-1">{listing.game}</div>
                    <h3 className="font-medium text-sm mb-2 line-clamp-1 group-hover:text-primary transition-colors">
                      {listing.title}
                    </h3>

                    <div className="flex items-center gap-2 mb-2 text-xs">
                      <div className="flex items-center gap-0.5">
                        <Star className="h-3 w-3 fill-amber-400 text-amber-400" />
                        <span>{listing.rating}</span>
                      </div>
                      <span className="text-muted-foreground">•</span>
                      <span className="text-muted-foreground">{listing.sales} sold</span>
                    </div>

                    <div className="flex items-center justify-between pt-2 border-t border-border/50">
                      <span className="text-sm font-bold text-primary">
                        Rp {formatPrice(listing.price)}
                      </span>
                      <span className="text-[10px] text-muted-foreground">@{listing.seller}</span>
                    </div>
                  </CardContent>
                </Card>
              </Link>
            ))}
          </div>
        </div>
      </section>

      {/* Features */}
      <section className="py-12">
        <div className="container mx-auto px-4">
          <div className="text-center mb-8">
            <h2 className="text-xl md:text-2xl font-bold mb-2">
              Why <span className="gradient-text">Remotra.gg</span>?
            </h2>
            <p className="text-sm text-muted-foreground">Safe & convenient game trading</p>
          </div>

          <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
            {features.map((feature) => (
              <Card key={feature.title} className="bg-card/50 border-border/50 hover:border-primary/30 transition-all">
                <CardContent className="p-4">
                  <div className={`h-10 w-10 rounded-xl ${feature.bgColor} flex items-center justify-center mb-3`}>
                    <feature.icon className={`h-5 w-5 ${feature.color}`} />
                  </div>
                  <h3 className="font-semibold text-sm mb-1">{feature.title}</h3>
                  <p className="text-xs text-muted-foreground">{feature.description}</p>
                </CardContent>
              </Card>
            ))}
          </div>
        </div>
      </section>

      {/* CTA */}
      <section className="py-16 relative">
        <div className="absolute inset-0 bg-gradient-to-r from-primary/5 via-accent/5 to-primary/5" />
        <div className="container mx-auto px-4 relative">
          <div className="max-w-2xl mx-auto text-center">
            <div className="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-accent/10 border border-accent/20 mb-4">
              <span className="relative flex h-1.5 w-1.5">
                <span className="animate-ping absolute inline-flex h-full w-full rounded-full bg-accent opacity-75" />
                <span className="relative inline-flex rounded-full h-1.5 w-1.5 bg-accent" />
              </span>
              <span className="text-xs text-accent font-medium">100K+ Gamers Trading Daily</span>
            </div>

            <h2 className="text-2xl md:text-3xl font-bold mb-3">
              Ready to <span className="gradient-text">Trade</span>?
            </h2>

            <p className="text-sm text-muted-foreground mb-6">
              Join the largest game trading community in Indonesia.
            </p>

            <div className="flex flex-col sm:flex-row gap-3 justify-center">
              <Link href="/register">
                <Button size="lg" className="gap-2 px-8 h-11 bg-accent text-accent-foreground hover:bg-accent/90">
                  Create Free Account
                  <ArrowRight className="h-4 w-4" />
                </Button>
              </Link>
              <Link href="/how-it-works">
                <Button size="lg" variant="outline" className="px-8 h-11 border-accent/30">
                  How It Works
                </Button>
              </Link>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
