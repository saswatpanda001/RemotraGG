"use client";

import { useState } from "react";
import Link from "next/link";
import {
  Search,
  Star,
  Shield,
  Award,
  ChevronRight,
  Users,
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

const topSellers = [
  {
    id: 1,
    name: "TopUpKing",
    verified: true,
    rating: 4.9,
    totalSales: 12345,
    responseTime: "< 5 min",
    specialties: ["Mobile Legends", "Free Fire"],
    badge: "Diamond",
    joinedAt: "Jan 2023",
  },
  {
    id: 2,
    name: "GameVault",
    verified: true,
    rating: 4.8,
    totalSales: 8765,
    responseTime: "< 10 min",
    specialties: ["Genshin Impact", "Honkai"],
    badge: "Platinum",
    joinedAt: "Mar 2023",
  },
  {
    id: 3,
    name: "ProBooster",
    verified: true,
    rating: 4.7,
    totalSales: 5432,
    responseTime: "< 15 min",
    specialties: ["Mobile Legends", "Valorant"],
    badge: "Gold",
    joinedAt: "Jun 2023",
  },
  {
    id: 4,
    name: "GenshinMart",
    verified: true,
    rating: 4.9,
    totalSales: 4321,
    responseTime: "< 5 min",
    specialties: ["Genshin Impact"],
    badge: "Gold",
    joinedAt: "Apr 2023",
  },
  {
    id: 5,
    name: "MLShop",
    verified: false,
    rating: 4.6,
    totalSales: 3210,
    responseTime: "< 30 min",
    specialties: ["Mobile Legends"],
    badge: "Silver",
    joinedAt: "Aug 2023",
  },
  {
    id: 6,
    name: "FFTopUp",
    verified: true,
    rating: 4.8,
    totalSales: 2987,
    responseTime: "< 10 min",
    specialties: ["Free Fire"],
    badge: "Silver",
    joinedAt: "Sep 2023",
  },
];

const badgeColors: Record<string, string> = {
  Diamond: "bg-cyan-500/20 text-cyan-400 border-cyan-500/30",
  Platinum: "bg-purple-500/20 text-purple-400 border-purple-500/30",
  Gold: "bg-amber-500/20 text-amber-400 border-amber-500/30",
  Silver: "bg-gray-400/20 text-gray-300 border-gray-400/30",
};

export default function SellersPage() {
  const [search, setSearch] = useState("");
  const [sortBy, setSortBy] = useState("sales");
  const [game, setGame] = useState("all");

  const filteredSellers = topSellers
    .filter((seller) => {
      const matchesSearch = seller.name.toLowerCase().includes(search.toLowerCase());
      const matchesGame = game === "all" || seller.specialties.some(s =>
        s.toLowerCase().includes(game.toLowerCase())
      );
      return matchesSearch && matchesGame;
    })
    .sort((a, b) => {
      if (sortBy === "sales") return b.totalSales - a.totalSales;
      if (sortBy === "rating") return b.rating - a.rating;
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
            <Award className="h-8 w-8 text-primary" />
            <h1 className="text-3xl md:text-4xl font-bold">
              <span className="gradient-text">Top Sellers</span>
            </h1>
          </div>
          <p className="text-muted-foreground ml-4 max-w-2xl">
            Discover our most trusted and highest-rated sellers. All featured sellers have been verified and maintain excellent customer satisfaction.
          </p>
        </div>
      </div>

      <div className="container mx-auto px-4 py-8">
        {/* Filters */}
        <div className="flex flex-col md:flex-row gap-4 items-start md:items-center justify-between mb-8">
          <div className="relative w-full md:w-80">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input
              placeholder="Search sellers..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              className="pl-10 bg-card/50 border-border/50"
            />
          </div>
          <div className="flex gap-3">
            <Select value={game} onValueChange={setGame}>
              <SelectTrigger className="w-48 bg-card/50 border-border/50">
                <SelectValue placeholder="All Games" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">All Games</SelectItem>
                <SelectItem value="mobile legends">Mobile Legends</SelectItem>
                <SelectItem value="genshin">Genshin Impact</SelectItem>
                <SelectItem value="free fire">Free Fire</SelectItem>
                <SelectItem value="valorant">Valorant</SelectItem>
              </SelectContent>
            </Select>
            <Select value={sortBy} onValueChange={setSortBy}>
              <SelectTrigger className="w-40 bg-card/50 border-border/50">
                <SelectValue placeholder="Sort by" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="sales">Most Sales</SelectItem>
                <SelectItem value="rating">Highest Rated</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </div>

        {/* Top 3 Featured */}
        <div className="grid md:grid-cols-3 gap-6 mb-8">
          {filteredSellers.slice(0, 3).map((seller, index) => (
            <Link key={seller.id} href={`/sellers/${seller.id}`}>
              <Card className={`relative overflow-hidden bg-card/50 border-border/50 hover:border-primary/50 transition-all duration-300 hover:-translate-y-1 ${
                index === 0 ? "md:scale-105 border-primary/30" : ""
              }`}>
                {index === 0 && (
                  <div className="absolute top-0 left-0 right-0 h-1 bg-gradient-to-r from-primary via-pink-500 to-accent" />
                )}
                <CardContent className="p-6">
                  <div className="flex items-center gap-4 mb-4">
                    <div className="relative">
                      <Avatar className="h-16 w-16 border-2 border-primary/30">
                        <AvatarFallback className="text-lg bg-primary/20 text-primary">
                          {seller.name.slice(0, 2).toUpperCase()}
                        </AvatarFallback>
                      </Avatar>
                      {index < 3 && (
                        <div className={`absolute -top-1 -right-1 h-6 w-6 rounded-full flex items-center justify-center text-xs font-bold ${
                          index === 0 ? "bg-gradient-to-r from-amber-400 to-yellow-500 text-yellow-950" :
                          index === 1 ? "bg-gradient-to-r from-gray-300 to-gray-400 text-gray-800" :
                          "bg-gradient-to-r from-amber-600 to-orange-600 text-amber-950"
                        }`}>
                          {index + 1}
                        </div>
                      )}
                    </div>
                    <div className="flex-1">
                      <div className="flex items-center gap-2">
                        <span className="font-bold text-lg">{seller.name}</span>
                        {seller.verified && <Shield className="h-4 w-4 text-accent" />}
                      </div>
                      <Badge className={`${badgeColors[seller.badge]} text-xs mt-1 border`}>
                        {seller.badge} Seller
                      </Badge>
                    </div>
                  </div>

                  <div className="grid grid-cols-2 gap-4 mb-4">
                    <div className="text-center p-3 rounded-lg bg-muted/50 border border-border/50">
                      <div className="flex items-center justify-center gap-1 mb-1">
                        <Star className="h-4 w-4 fill-amber-400 text-amber-400" />
                        <span className="font-bold">{seller.rating}</span>
                      </div>
                      <p className="text-xs text-muted-foreground">Rating</p>
                    </div>
                    <div className="text-center p-3 rounded-lg bg-muted/50 border border-border/50">
                      <p className="font-bold text-primary">{seller.totalSales.toLocaleString()}</p>
                      <p className="text-xs text-muted-foreground">Sales</p>
                    </div>
                  </div>

                  <div className="flex flex-wrap gap-1 mb-4">
                    {seller.specialties.map((spec) => (
                      <Badge key={spec} variant="outline" className="text-xs border-border/50">
                        {spec}
                      </Badge>
                    ))}
                  </div>

                  <div className="flex items-center justify-between text-sm text-muted-foreground">
                    <span>Response: <span className="text-accent">{seller.responseTime}</span></span>
                    <span>Since {seller.joinedAt}</span>
                  </div>
                </CardContent>
              </Card>
            </Link>
          ))}
        </div>

        {/* All Sellers */}
        <div className="flex items-center gap-2 mb-4">
          <Users className="h-5 w-5 text-primary" />
          <h2 className="text-xl font-bold">All Top Sellers</h2>
        </div>
        <div className="space-y-3">
          {filteredSellers.map((seller, index) => (
            <Link key={seller.id} href={`/sellers/${seller.id}`}>
              <Card className="bg-card/50 border-border/50 hover:border-primary/50 transition-all duration-300">
                <CardContent className="p-4">
                  <div className="flex items-center gap-4">
                    <div className="text-2xl font-bold text-muted-foreground/50 w-8">
                      #{index + 1}
                    </div>
                    <Avatar className="h-12 w-12 border border-primary/20">
                      <AvatarFallback className="bg-primary/20 text-primary">
                        {seller.name.slice(0, 2).toUpperCase()}
                      </AvatarFallback>
                    </Avatar>
                    <div className="flex-1">
                      <div className="flex items-center gap-2">
                        <span className="font-semibold">{seller.name}</span>
                        {seller.verified && <Shield className="h-4 w-4 text-accent" />}
                        <Badge className={`${badgeColors[seller.badge]} text-xs border`}>
                          {seller.badge}
                        </Badge>
                      </div>
                      <div className="flex flex-wrap gap-2 mt-1">
                        {seller.specialties.map((spec) => (
                          <span key={spec} className="text-xs text-muted-foreground">
                            {spec}
                          </span>
                        ))}
                      </div>
                    </div>
                    <div className="hidden md:flex items-center gap-8">
                      <div className="text-center">
                        <div className="flex items-center gap-1">
                          <Star className="h-4 w-4 fill-amber-400 text-amber-400" />
                          <span className="font-bold">{seller.rating}</span>
                        </div>
                        <p className="text-xs text-muted-foreground">Rating</p>
                      </div>
                      <div className="text-center">
                        <p className="font-bold text-primary">{seller.totalSales.toLocaleString()}</p>
                        <p className="text-xs text-muted-foreground">Sales</p>
                      </div>
                      <div className="text-center">
                        <p className="font-medium text-accent">{seller.responseTime}</p>
                        <p className="text-xs text-muted-foreground">Response</p>
                      </div>
                    </div>
                    <ChevronRight className="h-5 w-5 text-muted-foreground" />
                  </div>
                </CardContent>
              </Card>
            </Link>
          ))}
        </div>

        {filteredSellers.length === 0 && (
          <div className="text-center py-16">
            <Users className="w-16 h-16 mx-auto text-muted-foreground/30 mb-4" />
            <p className="text-muted-foreground mb-4">No sellers found matching your criteria</p>
            <Button
              variant="outline"
              onClick={() => { setSearch(""); setGame("all"); }}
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
