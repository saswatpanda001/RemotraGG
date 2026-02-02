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
  Users,
  Package,
} from "lucide-react";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Tabs, TabsList, TabsTrigger } from "@/components/ui/tabs";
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

const gameData: Record<string, { name: string; image: string; description: string; listings: number; sellers: number; rating: number }> = {
  "mobile-legends": {
    name: "Mobile Legends: Bang Bang",
    image: "/games/mobile-legends.png",
    description: "The most popular MOBA game in Southeast Asia with millions of active players daily.",
    listings: 15420,
    sellers: 1256,
    rating: 4.8,
  },
  "free-fire": {
    name: "Free Fire",
    image: "/games/free-fire.png",
    description: "Fast-paced battle royale game optimized for mobile gaming.",
    listings: 9870,
    sellers: 798,
    rating: 4.5,
  },
  "genshin-impact": {
    name: "Genshin Impact",
    image: "/games/genshin-impact.jpg",
    description: "Open-world action RPG with stunning visuals and immersive gameplay.",
    listings: 12350,
    sellers: 987,
    rating: 4.9,
  },
  "pubg-mobile": {
    name: "PUBG Mobile",
    image: "/games/pubg-mobile.jpg",
    description: "The original battle royale experience on mobile devices.",
    listings: 8540,
    sellers: 672,
    rating: 4.6,
  },
  "valorant": {
    name: "Valorant",
    image: "/games/valorant.jpg",
    description: "Tactical 5v5 character-based shooter.",
    listings: 7230,
    sellers: 565,
    rating: 4.7,
  },
  "honkai-star-rail": {
    name: "Honkai: Star Rail",
    image: "/games/honkai-star-rail.jpg",
    description: "Space fantasy RPG with turn-based combat.",
    listings: 5680,
    sellers: 454,
    rating: 4.8,
  },
};

const listings = [
  {
    id: 1,
    title: "5000 Diamonds + Bonus",
    price: 150000,
    seller: { name: "TopUpKing", rating: 4.9, verified: true },
    type: "Currency",
    delivery: "Instant",
    stock: 99,
    image: "/listings/mlbb-account.svg",
  },
  {
    id: 2,
    title: "Mythic Account - 50 Heroes",
    price: 2500000,
    seller: { name: "GameVault", rating: 4.8, verified: true },
    type: "Account",
    delivery: "1-24 hours",
    stock: 1,
    image: "/listings/mlbb-account.svg",
  },
  {
    id: 3,
    title: "Rank Boost to Mythic",
    price: 500000,
    seller: { name: "ProBooster", rating: 4.7, verified: true },
    type: "Service",
    delivery: "3-7 days",
    stock: 5,
    image: "/listings/mlbb-account.svg",
  },
  {
    id: 4,
    title: "Starlight Membership",
    price: 89000,
    seller: { name: "MLShop", rating: 4.6, verified: false },
    type: "Subscription",
    delivery: "Instant",
    stock: 50,
    image: "/listings/mlbb-account.svg",
  },
  {
    id: 5,
    title: "Weekly Pass Bundle",
    price: 45000,
    seller: { name: "TopUpKing", rating: 4.9, verified: true },
    type: "Subscription",
    delivery: "Instant",
    stock: 99,
    image: "/listings/mlbb-account.svg",
  },
  {
    id: 6,
    title: "Rare Skin Collection",
    price: 750000,
    seller: { name: "SkinMaster", rating: 4.5, verified: true },
    type: "Items",
    delivery: "1-6 hours",
    stock: 3,
    image: "/listings/mlbb-account.svg",
  },
];

const categories = ["All", "Currency", "Account", "Items", "Service", "Subscription"];

export default function GameDetailClient({ slug }: { slug: string }) {
  const game = gameData[slug] || {
    name: slug.replace(/-/g, " ").replace(/\b\w/g, l => l.toUpperCase()),
    image: "/games/mobile-legends.png",
    description: "Game marketplace listings",
    listings: 0,
    sellers: 0,
    rating: 0
  };

  const [search, setSearch] = useState("");
  const [category, setCategory] = useState("All");
  const [sortBy, setSortBy] = useState("popular");
  const [priceRange, setPriceRange] = useState([0, 5000000]);
  const [viewMode, setViewMode] = useState<"grid" | "list">("grid");
  const [verifiedOnly, setVerifiedOnly] = useState(false);

  const filteredListings = listings
    .filter((listing) => {
      const matchesSearch = listing.title.toLowerCase().includes(search.toLowerCase());
      const matchesCategory = category === "All" || listing.type === category;
      const matchesPrice = listing.price >= priceRange[0] && listing.price <= priceRange[1];
      const matchesVerified = !verifiedOnly || listing.seller.verified;
      return matchesSearch && matchesCategory && matchesPrice && matchesVerified;
    })
    .sort((a, b) => {
      if (sortBy === "popular") return b.seller.rating - a.seller.rating;
      if (sortBy === "price-low") return a.price - b.price;
      if (sortBy === "price-high") return b.price - a.price;
      return 0;
    });

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      minimumFractionDigits: 0,
    }).format(price);
  };

  return (
    <div className="min-h-screen relative">
      {/* Background */}
      <div className="fixed inset-0 -z-10">
        <div className="absolute inset-0 bg-gradient-to-br from-background via-background to-primary/5" />
        <div className="absolute inset-0 grid-overlay opacity-30" />
      </div>

      {/* Hero */}
      <div className="relative h-72 md:h-96 overflow-hidden">
        <Image
          src={game.image}
          alt={game.name}
          fill
          className="object-cover"
        />
        <div className="absolute inset-0 bg-gradient-to-t from-background via-background/70 to-transparent" />
        <div className="absolute inset-0 bg-gradient-to-r from-primary/20 via-transparent to-accent/20" />

        <div className="absolute bottom-0 left-0 right-0 p-6 container mx-auto">
          <div className="flex items-center gap-3 mb-2">
            <div className="h-12 w-1 bg-gradient-to-b from-primary to-accent rounded-full" />
            <h1 className="text-3xl md:text-4xl font-bold">
              <span className="gradient-text">{game.name}</span>
            </h1>
          </div>
          <p className="text-muted-foreground ml-4 max-w-2xl mb-4">{game.description}</p>

          <div className="flex items-center gap-6 ml-4 text-sm">
            <div className="flex items-center gap-2">
              <Package className="h-4 w-4 text-primary" />
              <span>{game.listings.toLocaleString()} listings</span>
            </div>
            <div className="flex items-center gap-2">
              <Users className="h-4 w-4 text-accent" />
              <span>{game.sellers} sellers</span>
            </div>
            <div className="flex items-center gap-2">
              <Star className="h-4 w-4 fill-amber-400 text-amber-400" />
              <span>{game.rating}</span>
            </div>
          </div>
        </div>
      </div>

      {/* Categories Tabs */}
      <div className="border-b border-border/50 sticky top-16 bg-background/95 backdrop-blur z-40">
        <div className="container mx-auto px-4">
          <Tabs value={category} onValueChange={setCategory} className="w-full">
            <TabsList className="h-12 w-full justify-start rounded-none border-0 bg-transparent p-0 gap-1">
              {categories.map((cat) => (
                <TabsTrigger
                  key={cat}
                  value={cat}
                  className="rounded-none border-b-2 border-transparent data-[state=active]:border-primary data-[state=active]:bg-transparent data-[state=active]:text-primary px-4 transition-all"
                >
                  {cat}
                </TabsTrigger>
              ))}
            </TabsList>
          </Tabs>
        </div>
      </div>

      {/* Content */}
      <div className="container mx-auto px-4 py-6">
        {/* Filters Bar */}
        <div className="flex flex-col md:flex-row gap-4 items-start md:items-center justify-between mb-6">
          <div className="flex gap-3 w-full md:w-auto">
            <div className="relative flex-1 md:w-80">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Search listings..."
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                className="pl-10 bg-card/50 border-border/50"
              />
            </div>

            <Sheet>
              <SheetTrigger asChild>
                <Button variant="outline" className="gap-2 border-border/50 bg-card/50">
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
                  <div className="space-y-4">
                    <Label>Delivery</Label>
                    <div className="space-y-2">
                      {["Instant", "1-24 hours", "1-7 days"].map((delivery) => (
                        <div key={delivery} className="flex items-center gap-2">
                          <Checkbox id={delivery} />
                          <label htmlFor={delivery} className="text-sm">{delivery}</label>
                        </div>
                      ))}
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
          </div>

          <div className="flex items-center gap-3">
            <Select value={sortBy} onValueChange={setSortBy}>
              <SelectTrigger className="w-40 bg-card/50 border-border/50">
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

        {/* Results */}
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
              onClick={() => { setSearch(""); setCategory("All"); setVerifiedOnly(false); }}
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
