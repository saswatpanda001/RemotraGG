"use client";

import { useState } from "react";
import Link from "next/link";
import Image from "next/image";
import {
  Search,
  Star,
  Shield,
  Clock,
  SlidersHorizontal,
  Grid,
  List,
  TrendingUp,
  Zap,
  Package,
} from "lucide-react";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Sheet,
  SheetContent,
  SheetDescription,
  SheetHeader,
  SheetTitle,
  SheetTrigger,
} from "@/components/ui/sheet";
import { Slider } from "@/components/ui/slider";
import { Checkbox } from "@/components/ui/checkbox";
import { Label } from "@/components/ui/label";
import { Separator } from "@/components/ui/separator";

const featuredListings = [
  {
    id: 1,
    title: "Mythic Glory Account + 100 Skins",
    price: 2500000,
    seller: { name: "ProGamer99", rating: 4.9, verified: true },
    game: "Mobile Legends",
    type: "Account",
    delivery: "1-24 hours",
    image: "/listings/mlbb-account.svg",
    featured: true,
  },
  {
    id: 2,
    title: "AR 58 Account - Raiden + Nahida C2",
    price: 1800000,
    seller: { name: "GenshinTrade", rating: 5.0, verified: true },
    game: "Genshin Impact",
    type: "Account",
    delivery: "1-6 hours",
    image: "/listings/genshin-account.svg",
    featured: true,
  },
];

const allListings = [
  {
    id: 3,
    title: "5000 Diamonds + Bonus",
    price: 150000,
    seller: { name: "TopUpKing", rating: 4.9, verified: true },
    game: "Mobile Legends",
    type: "Currency",
    delivery: "Instant",
    image: "/listings/mlbb-account.svg",
  },
  {
    id: 4,
    title: "Starlight Membership",
    price: 89000,
    seller: { name: "MLShop", rating: 4.6, verified: false },
    game: "Mobile Legends",
    type: "Subscription",
    delivery: "Instant",
    image: "/listings/mlbb-account.svg",
  },
  {
    id: 5,
    title: "Level 80 Bundle + Rare Skins",
    price: 750000,
    seller: { name: "FFKing", rating: 4.8, verified: true },
    game: "Free Fire",
    type: "Account",
    delivery: "1-6 hours",
    image: "/listings/ff-bundle.svg",
  },
  {
    id: 6,
    title: "Conqueror Account + M416 Glacier",
    price: 3200000,
    seller: { name: "PubgPro", rating: 4.7, verified: true },
    game: "PUBG Mobile",
    type: "Account",
    delivery: "1-24 hours",
    image: "/listings/pubg-account.svg",
  },
  {
    id: 7,
    title: "3280 Genesis Crystals",
    price: 750000,
    seller: { name: "GenshinMart", rating: 4.9, verified: true },
    game: "Genshin Impact",
    type: "Currency",
    delivery: "Instant",
    image: "/listings/genshin-account.svg",
  },
  {
    id: 8,
    title: "Rank Boost to Mythic",
    price: 500000,
    seller: { name: "ProBooster", rating: 4.7, verified: true },
    game: "Mobile Legends",
    type: "Service",
    delivery: "3-7 days",
    image: "/listings/mlbb-account.svg",
  },
];

const games = ["All Games", "Mobile Legends", "Genshin Impact", "Free Fire", "PUBG Mobile", "Valorant"];
const categories = ["All", "Currency", "Account", "Items", "Service", "Subscription"];

export default function MarketplacePage() {
  const [search, setSearch] = useState("");
  const [game, setGame] = useState("All Games");
  const [category, setCategory] = useState("All");
  const [sortBy, setSortBy] = useState("popular");
  const [priceRange, setPriceRange] = useState([0, 5000000]);
  const [viewMode, setViewMode] = useState<"grid" | "list">("grid");
  const [verifiedOnly, setVerifiedOnly] = useState(false);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      minimumFractionDigits: 0,
    }).format(price);
  };

  const filteredListings = allListings
    .filter((listing) => {
      const matchesSearch = listing.title.toLowerCase().includes(search.toLowerCase());
      const matchesGame = game === "All Games" || listing.game === game;
      const matchesCategory = category === "All" || listing.type === category;
      const matchesPrice = listing.price >= priceRange[0] && listing.price <= priceRange[1];
      const matchesVerified = !verifiedOnly || listing.seller.verified;
      return matchesSearch && matchesGame && matchesCategory && matchesPrice && matchesVerified;
    })
    .sort((a, b) => {
      if (sortBy === "popular") return b.seller.rating - a.seller.rating;
      if (sortBy === "price-low") return a.price - b.price;
      if (sortBy === "price-high") return b.price - a.price;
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
              <span className="gradient-text">Marketplace</span>
            </h1>
          </div>
          <p className="text-muted-foreground ml-4 max-w-xl mb-6">
            Thousands of game items, accounts, and services from verified sellers
          </p>

          {/* Search Bar */}
          <div className="flex gap-3 max-w-2xl ml-4">
            <div className="relative flex-1">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Search items, games, sellers..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                className="pl-10 h-11 bg-card/50 border-border/50"
              />
            </div>
            <Select value={game} onValueChange={setGame}>
              <SelectTrigger className="w-44 h-11 bg-card/50 border-border/50">
                <SelectValue placeholder="Select game" />
              </SelectTrigger>
              <SelectContent>
                {games.map((g) => (
                  <SelectItem key={g} value={g}>{g}</SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
        </div>
      </div>

      <div className="container mx-auto px-4 py-8">
        {/* Featured Section */}
        <div className="flex items-center gap-2 mb-4">
          <TrendingUp className="h-5 w-5 text-primary" />
          <h2 className="text-xl font-bold">Featured Listings</h2>
        </div>
        <div className="grid md:grid-cols-2 gap-4 mb-10">
          {featuredListings.map((listing) => (
            <Link key={listing.id} href={`/listing/${listing.id}`}>
              <Card className="group overflow-hidden bg-card/50 border-border/50 hover:border-primary/50 transition-all duration-300">
                <div className="flex">
                  <div className="relative w-44 h-36 flex-shrink-0">
                    <Image
                      src={listing.image}
                      alt={listing.title}
                      fill
                      className="object-cover"
                    />
                    <Badge className="absolute top-2 left-2 bg-gradient-to-r from-primary to-pink-500">
                      <Zap className="h-3 w-3 mr-1" />
                      Featured
                    </Badge>
                  </div>
                  <CardContent className="flex-1 p-4">
                    <Badge variant="secondary" className="mb-2 bg-card">{listing.type}</Badge>
                    <h3 className="font-semibold mb-1 group-hover:text-primary transition-colors line-clamp-1">
                      {listing.title}
                    </h3>
                    <p className="text-xs text-muted-foreground mb-2">{listing.game}</p>
                    <div className="flex items-center gap-2 mb-2">
                      <Avatar className="h-5 w-5">
                        <AvatarFallback className="text-[10px] bg-primary/20">
                          {listing.seller.name.slice(0, 2)}
                        </AvatarFallback>
                      </Avatar>
                      <span className="text-xs">{listing.seller.name}</span>
                      {listing.seller.verified && <Shield className="h-3 w-3 text-accent" />}
                      <Star className="h-3 w-3 fill-amber-400 text-amber-400 ml-auto" />
                      <span className="text-xs">{listing.seller.rating}</span>
                    </div>
                    <div className="flex items-center justify-between">
                      <span className="text-xs text-muted-foreground flex items-center gap-1">
                        <Clock className="h-3 w-3" />
                        {listing.delivery}
                      </span>
                      <p className="font-bold text-primary">{formatPrice(listing.price)}</p>
                    </div>
                  </CardContent>
                </div>
              </Card>
            </Link>
          ))}
        </div>

        {/* Filters Bar */}
        <div className="flex flex-col md:flex-row gap-4 items-start md:items-center justify-between mb-6">
          <div className="flex gap-2 flex-wrap">
            {categories.map((cat) => (
              <Button
                key={cat}
                variant={category === cat ? "default" : "outline"}
                size="sm"
                onClick={() => setCategory(cat)}
                className={category === cat ? "" : "border-border/50 bg-card/50"}
              >
                {cat}
              </Button>
            ))}
          </div>

          <div className="flex items-center gap-3">
            <Sheet>
              <SheetTrigger asChild>
                <Button variant="outline" size="sm" className="gap-2 border-border/50 bg-card/50">
                  <SlidersHorizontal className="h-4 w-4" />
                  Filters
                </Button>
              </SheetTrigger>
              <SheetContent>
                <SheetHeader>
                  <SheetTitle>Filters</SheetTitle>
                  <SheetDescription>Refine your search results</SheetDescription>
                </SheetHeader>
                <div className="space-y-6 mt-6">
                  <div className="space-y-4">
                    <Label>Price Range</Label>
                    <Slider
                      value={priceRange}
                      onValueChange={setPriceRange}
                      max={5000000}
                      step={50000}
                    />
                    <div className="flex justify-between text-sm text-muted-foreground">
                      <span>{formatPrice(priceRange[0])}</span>
                      <span>{formatPrice(priceRange[1])}</span>
                    </div>
                  </div>
                  <Separator />
                  <div className="flex items-center gap-2">
                    <Checkbox
                      id="verified"
                      checked={verifiedOnly}
                      onCheckedChange={(checked) => setVerifiedOnly(checked as boolean)}
                    />
                    <label htmlFor="verified" className="text-sm">Verified sellers only</label>
                  </div>
                </div>
              </SheetContent>
            </Sheet>

            <Select value={sortBy} onValueChange={setSortBy}>
              <SelectTrigger className="w-36 bg-card/50 border-border/50">
                <SelectValue placeholder="Sort by" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="popular">Most Popular</SelectItem>
                <SelectItem value="price-low">Price: Low to High</SelectItem>
                <SelectItem value="price-high">Price: High to Low</SelectItem>
              </SelectContent>
            </Select>

            <div className="flex border border-border/50 rounded-lg overflow-hidden bg-card/50">
              <Button
                variant={viewMode === "grid" ? "default" : "ghost"}
                size="icon"
                className="rounded-none h-9 w-9"
                onClick={() => setViewMode("grid")}
              >
                <Grid className="h-4 w-4" />
              </Button>
              <Button
                variant={viewMode === "list" ? "default" : "ghost"}
                size="icon"
                className="rounded-none h-9 w-9"
                onClick={() => setViewMode("list")}
              >
                <List className="h-4 w-4" />
              </Button>
            </div>
          </div>
        </div>

        {/* Results Count */}
        <p className="text-sm text-muted-foreground mb-4">
          {filteredListings.length} listings found
        </p>

        {/* Listings Grid */}
        <div className={viewMode === "grid" ? "grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4" : "space-y-4"}>
          {filteredListings.map((listing) => (
            <Link key={listing.id} href={`/listing/${listing.id}`}>
              <Card className={`group overflow-hidden bg-card/50 border-border/50 hover:border-primary/50 transition-all duration-300 hover:-translate-y-1 ${viewMode === "list" ? "flex" : ""}`}>
                <div className={`relative ${viewMode === "list" ? "w-36 h-24" : "aspect-[4/3]"} overflow-hidden`}>
                  <Image
                    src={listing.image}
                    alt={listing.title}
                    fill
                    className="object-cover transition-transform duration-300 group-hover:scale-105"
                  />
                  <Badge variant="secondary" className="absolute top-2 left-2 bg-black/50 backdrop-blur-sm text-[10px]">
                    {listing.type}
                  </Badge>
                </div>
                <CardContent className={`p-3 ${viewMode === "list" ? "flex-1" : ""}`}>
                  <p className="text-[10px] text-primary font-medium mb-1">{listing.game}</p>
                  <h3 className="font-semibold text-sm mb-2 group-hover:text-primary transition-colors line-clamp-1">
                    {listing.title}
                  </h3>
                  <div className="flex items-center gap-2 mb-2">
                    <Avatar className="h-4 w-4">
                      <AvatarFallback className="text-[8px] bg-primary/20">
                        {listing.seller.name.slice(0, 2)}
                      </AvatarFallback>
                    </Avatar>
                    <span className="text-[10px] text-muted-foreground">{listing.seller.name}</span>
                    {listing.seller.verified && <Shield className="h-3 w-3 text-accent" />}
                    <Star className="h-3 w-3 fill-amber-400 text-amber-400 ml-auto" />
                    <span className="text-[10px]">{listing.seller.rating}</span>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-[10px] text-muted-foreground flex items-center gap-1">
                      <Clock className="h-3 w-3" />
                      {listing.delivery}
                    </span>
                    <p className="font-bold text-sm text-primary">{formatPrice(listing.price)}</p>
                  </div>
                </CardContent>
              </Card>
            </Link>
          ))}
        </div>

        {filteredListings.length === 0 && (
          <div className="text-center py-16">
            <Package className="w-16 h-16 mx-auto text-muted-foreground/30 mb-4" />
            <p className="text-muted-foreground mb-4">No listings found matching your criteria</p>
            <Button
              variant="outline"
              onClick={() => {
                setSearch("");
                setGame("All Games");
                setCategory("All");
                setVerifiedOnly(false);
              }}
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
