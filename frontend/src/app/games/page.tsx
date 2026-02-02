"use client";

import { useState, useMemo } from "react";
import Link from "next/link";
import Image from "next/image";
import { Search, Filter, TrendingUp, Users, Package, Gamepad2, Star } from "lucide-react";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

const games = [
  // A
  { id: 101, slug: "apex-legends", name: "Apex Legends", image: "/games/apex-legends.jpg", category: "Battle Royale", listings: 4520, activeSellers: 342, rating: 4.6, trending: false },
  { id: 102, slug: "arena-of-valor", name: "Arena of Valor", image: "/games/arena-of-valor.jpg", category: "MOBA", listings: 3210, activeSellers: 256, rating: 4.4, trending: false },
  // B
  { id: 201, slug: "brawl-stars", name: "Brawl Stars", image: "/games/brawl-stars.jpg", category: "Action", listings: 2890, activeSellers: 198, rating: 4.5, trending: false },
  { id: 202, slug: "black-desert", name: "Black Desert Online", image: "/games/black-desert.jpg", category: "MMORPG", listings: 3450, activeSellers: 276, rating: 4.3, trending: false },
  // C
  { id: 301, slug: "call-of-duty-mobile", name: "Call of Duty: Mobile", image: "/games/cod-mobile.jpg", category: "FPS", listings: 6780, activeSellers: 512, rating: 4.7, trending: true },
  { id: 302, slug: "clash-of-clans", name: "Clash of Clans", image: "/games/clash-of-clans.jpg", category: "Strategy", listings: 4120, activeSellers: 345, rating: 4.5, trending: false },
  { id: 303, slug: "clash-royale", name: "Clash Royale", image: "/games/clash-royale.jpg", category: "Strategy", listings: 3560, activeSellers: 287, rating: 4.4, trending: false },
  // D
  { id: 401, slug: "dota-2", name: "Dota 2", image: "/games/dota-2.jpg", category: "MOBA", listings: 5670, activeSellers: 423, rating: 4.7, trending: false },
  { id: 402, slug: "dragon-ball-legends", name: "Dragon Ball Legends", image: "/games/db-legends.jpg", category: "Fighting", listings: 1890, activeSellers: 145, rating: 4.3, trending: false },
  // E
  { id: 501, slug: "escape-from-tarkov", name: "Escape from Tarkov", image: "/games/tarkov.jpg", category: "FPS", listings: 2340, activeSellers: 187, rating: 4.5, trending: false },
  // F
  { id: 601, slug: "free-fire", name: "Free Fire", image: "/games/free-fire.png", category: "Battle Royale", listings: 9870, activeSellers: 798, rating: 4.5, trending: false },
  { id: 602, slug: "fortnite", name: "Fortnite", image: "/games/fortnite.jpg", category: "Battle Royale", listings: 7890, activeSellers: 634, rating: 4.6, trending: true },
  { id: 603, slug: "fifa-mobile", name: "FIFA Mobile", image: "/games/fifa-mobile.jpg", category: "Sports", listings: 2560, activeSellers: 198, rating: 4.2, trending: false },
  // G
  { id: 701, slug: "genshin-impact", name: "Genshin Impact", image: "/games/genshin-impact.jpg", category: "RPG", listings: 12350, activeSellers: 987, rating: 4.9, trending: true },
  { id: 702, slug: "growtopia", name: "Growtopia", image: "/games/growtopia.jpg", category: "Sandbox", listings: 3450, activeSellers: 267, rating: 4.3, trending: false },
  // H
  { id: 801, slug: "honkai-star-rail", name: "Honkai: Star Rail", image: "/games/honkai-star-rail.jpg", category: "RPG", listings: 5680, activeSellers: 454, rating: 4.8, trending: true },
  { id: 802, slug: "honkai-impact-3rd", name: "Honkai Impact 3rd", image: "/games/honkai-impact.jpg", category: "Action RPG", listings: 2890, activeSellers: 234, rating: 4.6, trending: false },
  // I
  { id: 901, slug: "identity-v", name: "Identity V", image: "/games/identity-v.jpg", category: "Horror", listings: 1780, activeSellers: 143, rating: 4.4, trending: false },
  // L
  { id: 1001, slug: "league-of-legends", name: "League of Legends", image: "/games/league-of-legends.jpg", category: "MOBA", listings: 8920, activeSellers: 723, rating: 4.7, trending: true },
  { id: 1002, slug: "lords-mobile", name: "Lords Mobile", image: "/games/lords-mobile.jpg", category: "Strategy", listings: 2340, activeSellers: 187, rating: 4.2, trending: false },
  // M
  { id: 1101, slug: "mobile-legends", name: "Mobile Legends", image: "/games/mobile-legends.png", category: "MOBA", listings: 15420, activeSellers: 1256, rating: 4.8, trending: true },
  { id: 1102, slug: "minecraft", name: "Minecraft", image: "/games/minecraft.jpg", category: "Sandbox", listings: 4560, activeSellers: 367, rating: 4.8, trending: false },
  // N
  { id: 1201, slug: "naraka-bladepoint", name: "Naraka: Bladepoint", image: "/games/naraka.jpg", category: "Battle Royale", listings: 1890, activeSellers: 156, rating: 4.4, trending: false },
  // O
  { id: 1301, slug: "one-punch-man", name: "One Punch Man: The Strongest", image: "/games/one-punch-man.jpg", category: "RPG", listings: 1230, activeSellers: 98, rating: 4.2, trending: false },
  // P
  { id: 1401, slug: "pubg-mobile", name: "PUBG Mobile", image: "/games/pubg-mobile.jpg", category: "Battle Royale", listings: 8540, activeSellers: 672, rating: 4.6, trending: true },
  { id: 1402, slug: "pokemon-go", name: "Pokemon GO", image: "/games/pokemon-go.jpg", category: "AR", listings: 2670, activeSellers: 213, rating: 4.4, trending: false },
  // R
  { id: 1501, slug: "roblox", name: "Roblox", image: "/games/roblox.jpg", category: "Sandbox", listings: 6780, activeSellers: 534, rating: 4.5, trending: true },
  { id: 1502, slug: "ragnarok-m", name: "Ragnarok M: Eternal Love", image: "/games/ragnarok-m.jpg", category: "MMORPG", listings: 3450, activeSellers: 278, rating: 4.4, trending: false },
  { id: 1503, slug: "rise-of-kingdoms", name: "Rise of Kingdoms", image: "/games/rise-of-kingdoms.jpg", category: "Strategy", listings: 2890, activeSellers: 234, rating: 4.3, trending: false },
  // S
  { id: 1601, slug: "stumble-guys", name: "Stumble Guys", image: "/games/stumble-guys.jpg", category: "Party", listings: 1560, activeSellers: 123, rating: 4.2, trending: false },
  { id: 1602, slug: "steam-wallet", name: "Steam Wallet", image: "/games/steam.jpg", category: "Wallet", listings: 5670, activeSellers: 456, rating: 4.7, trending: false },
  // T
  { id: 1701, slug: "tower-of-fantasy", name: "Tower of Fantasy", image: "/games/tower-of-fantasy.jpg", category: "RPG", listings: 2340, activeSellers: 187, rating: 4.4, trending: false },
  // U
  { id: 1801, slug: "undawn", name: "Undawn", image: "/games/undawn.jpg", category: "Survival", listings: 890, activeSellers: 72, rating: 4.1, trending: false },
  // V
  { id: 1901, slug: "valorant", name: "Valorant", image: "/games/valorant.jpg", category: "FPS", listings: 7230, activeSellers: 565, rating: 4.7, trending: true },
  // W
  { id: 2001, slug: "wuthering-waves", name: "Wuthering Waves", image: "/games/wuthering-waves.jpg", category: "RPG", listings: 3450, activeSellers: 278, rating: 4.6, trending: true },
  { id: 2002, slug: "world-of-warcraft", name: "World of Warcraft", image: "/games/wow.jpg", category: "MMORPG", listings: 4560, activeSellers: 367, rating: 4.5, trending: false },
  // Z
  { id: 2101, slug: "zenless-zone-zero", name: "Zenless Zone Zero", image: "/games/zenless-zone-zero.jpg", category: "Action RPG", listings: 4120, activeSellers: 334, rating: 4.7, trending: true },
];

const ALPHABET = ["#", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"];

const categories = ["All", "MOBA", "Battle Royale", "RPG", "FPS", "Action RPG", "MMORPG", "Strategy", "Sandbox", "Sports", "Fighting", "Party", "Survival"];

export default function GamesPage() {
  const [search, setSearch] = useState("");
  const [category, setCategory] = useState("All");
  const [sortBy, setSortBy] = useState("popular");
  const [selectedLetter, setSelectedLetter] = useState<string | null>(null);

  // Calculate which letters have games
  const availableLetters = useMemo(() => {
    const letters = new Set<string>();
    games.forEach((game) => {
      const firstChar = game.name.charAt(0).toUpperCase();
      if (/[A-Z]/.test(firstChar)) {
        letters.add(firstChar);
      } else if (/[0-9]/.test(firstChar)) {
        letters.add("#");
      }
    });
    return letters;
  }, []);

  const filteredGames = games
    .filter((game) => {
      const matchesSearch = game.name.toLowerCase().includes(search.toLowerCase());
      const matchesCategory = category === "All" || game.category === category;

      // Letter filter
      let matchesLetter = true;
      if (selectedLetter) {
        const firstChar = game.name.charAt(0).toUpperCase();
        if (selectedLetter === "#") {
          matchesLetter = /[0-9]/.test(firstChar);
        } else {
          matchesLetter = firstChar === selectedLetter;
        }
      }

      return matchesSearch && matchesCategory && matchesLetter;
    })
    .sort((a, b) => {
      if (sortBy === "popular") return b.listings - a.listings;
      if (sortBy === "name") return a.name.localeCompare(b.name);
      if (sortBy === "trending") return (b.trending ? 1 : 0) - (a.trending ? 1 : 0);
      return 0;
    });

  return (
    <div className="min-h-screen relative">
      {/* Background */}
      <div className="fixed inset-0 -z-10">
        <div className="absolute inset-0 bg-gradient-to-br from-background via-background to-primary/5" />
        <div className="absolute inset-0 grid-overlay opacity-30" />
      </div>

      {/* Hero */}
      <div className="relative py-12 overflow-hidden">
        <div className="absolute inset-0 bg-gradient-to-r from-primary/10 via-transparent to-accent/10" />
        <div className="container mx-auto px-4 relative">
          <div className="flex items-center gap-3 mb-3">
            <div className="h-10 w-1 bg-gradient-to-b from-primary to-accent rounded-full" />
            <h1 className="text-3xl md:text-4xl font-bold">
              Browse <span className="gradient-text">Games</span>
            </h1>
          </div>
          <p className="text-muted-foreground ml-4 max-w-xl">
            Discover items, accounts, and services from the most popular games
          </p>
        </div>
      </div>

      {/* A-Z Alphabetical Filter */}
      <div className="container mx-auto px-4 py-4">
        <div className="bg-card/30 backdrop-blur-sm border border-border/50 rounded-xl p-4">
          <div className="flex items-center gap-2 mb-3">
            <span className="text-sm font-medium text-muted-foreground">Browse by letter:</span>
            {selectedLetter && (
              <Badge
                variant="secondary"
                className="bg-primary/20 text-primary border border-primary/30 cursor-pointer hover:bg-primary/30"
                onClick={() => setSelectedLetter(null)}
              >
                {selectedLetter} ×
              </Badge>
            )}
          </div>
          <div className="flex flex-wrap gap-1">
            {ALPHABET.map((letter) => {
              const hasGames = availableLetters.has(letter);
              const isSelected = selectedLetter === letter;

              return (
                <button
                  key={letter}
                  onClick={() => hasGames && setSelectedLetter(isSelected ? null : letter)}
                  disabled={!hasGames}
                  className={`
                    w-9 h-9 rounded-lg font-bold text-sm transition-all duration-200
                    ${isSelected
                      ? "bg-gradient-to-br from-primary to-pink-500 text-white shadow-lg shadow-primary/30 scale-110"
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
        </div>
      </div>

      {/* Filters */}
      <div className="container mx-auto px-4 py-4">
        <div className="flex flex-col md:flex-row gap-4 items-start md:items-center justify-between">
          <div className="flex flex-1 gap-3 w-full md:w-auto">
            <div className="relative flex-1 max-w-sm">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Search games..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                className="pl-10 bg-card/50 border-border/50"
              />
            </div>
            <Select value={category} onValueChange={setCategory}>
              <SelectTrigger className="w-40 bg-card/50 border-border/50">
                <Filter className="h-4 w-4 mr-2" />
                <SelectValue placeholder="Category" />
              </SelectTrigger>
              <SelectContent>
                {categories.map((cat) => (
                  <SelectItem key={cat} value={cat}>
                    {cat}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
          <div className="flex items-center gap-3">
            <span className="text-sm text-muted-foreground">
              {filteredGames.length} game{filteredGames.length !== 1 ? "s" : ""}
            </span>
            <Select value={sortBy} onValueChange={setSortBy}>
              <SelectTrigger className="w-36 bg-card/50 border-border/50">
                <SelectValue placeholder="Sort by" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="popular">Most Popular</SelectItem>
                <SelectItem value="trending">Trending</SelectItem>
                <SelectItem value="name">Name A-Z</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </div>
      </div>

      {/* Games Grid */}
      <div className="container mx-auto px-4 pb-12">
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
          {filteredGames.map((game) => (
            <Link key={game.id} href={`/games/${game.slug}`}>
              <Card className="group overflow-hidden bg-card/50 border-border/50 hover:border-primary/50 transition-all duration-300 hover:-translate-y-1">
                <div className="relative aspect-[16/10] overflow-hidden">
                  <Image
                    src={game.image}
                    alt={game.name}
                    fill
                    className="object-cover transition-transform duration-500 group-hover:scale-105"
                  />
                  <div className="absolute inset-0 bg-gradient-to-t from-black/80 via-black/30 to-transparent" />

                  {game.trending && (
                    <Badge className="absolute top-3 right-3 bg-gradient-to-r from-primary to-pink-500">
                      <TrendingUp className="h-3 w-3 mr-1" />
                      Trending
                    </Badge>
                  )}

                  <Badge variant="secondary" className="absolute top-3 left-3 bg-black/50 backdrop-blur-sm">
                    {game.category}
                  </Badge>

                  <div className="absolute bottom-3 left-3 right-3">
                    <h3 className="text-xl font-bold text-white mb-1">{game.name}</h3>
                    <div className="flex items-center gap-1">
                      <Star className="w-3 h-3 fill-amber-400 text-amber-400" />
                      <span className="text-sm text-white/80">{game.rating}</span>
                    </div>
                  </div>
                </div>

                <CardContent className="p-4">
                  <div className="flex items-center justify-between text-sm">
                    <div className="flex items-center gap-1 text-muted-foreground">
                      <Package className="h-4 w-4" />
                      <span>{game.listings.toLocaleString()} listings</span>
                    </div>
                    <div className="flex items-center gap-1 text-muted-foreground">
                      <Users className="h-4 w-4" />
                      <span>{game.activeSellers} sellers</span>
                    </div>
                  </div>
                </CardContent>
              </Card>
            </Link>
          ))}
        </div>

        {filteredGames.length === 0 && (
          <div className="text-center py-16">
            <Gamepad2 className="w-16 h-16 mx-auto text-muted-foreground/30 mb-4" />
            <p className="text-muted-foreground mb-4">No games found matching your criteria</p>
            <Button
              variant="outline"
              onClick={() => { setSearch(""); setCategory("All"); setSelectedLetter(null); }}
              className="border-primary/30"
            >
              Clear filters
            </Button>
          </div>
        )}
      </div>
    </div>
  );
}
