"use client";

import { useState } from "react";
import Link from "next/link";
import Image from "next/image";
import {
  Plus,
  Search,
  Filter,
  MoreVertical,
  Edit,
  Trash2,
  Eye,
  EyeOff,
  TrendingUp,
  Package,
  DollarSign,
  Clock,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Card, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";

const stats = [
  { label: "Total Listings", value: "24", icon: Package, change: "+3 this week" },
  { label: "Total Views", value: "12.5K", icon: Eye, change: "+18% this month" },
  { label: "Total Sales", value: "Rp 12.5M", icon: DollarSign, change: "+12% this month" },
  { label: "Avg. Response", value: "< 5 min", icon: Clock, change: "Excellent" },
];

const listings = [
  {
    id: 1,
    title: "5000 Diamonds + Bonus",
    game: "Mobile Legends",
    price: 150000,
    stock: 99,
    sold: 234,
    views: 1234,
    status: "active",
    image: "/listings/mlbb-account.svg",
    createdAt: "2024-01-15",
  },
  {
    id: 2,
    title: "Starlight Membership",
    game: "Mobile Legends",
    price: 89000,
    stock: 50,
    sold: 156,
    views: 890,
    status: "active",
    image: "/listings/mlbb-account.svg",
    createdAt: "2024-01-10",
  },
  {
    id: 3,
    title: "Mythic Account - 50 Heroes",
    game: "Mobile Legends",
    price: 2500000,
    stock: 0,
    sold: 1,
    views: 567,
    status: "sold",
    image: "/listings/mlbb-account.svg",
    createdAt: "2024-01-05",
  },
  {
    id: 4,
    title: "Weekly Pass Bundle",
    game: "Mobile Legends",
    price: 45000,
    stock: 99,
    sold: 89,
    views: 432,
    status: "paused",
    image: "/listings/mlbb-account.svg",
    createdAt: "2024-01-01",
  },
];

export default function SellManagePage() {
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      minimumFractionDigits: 0,
    }).format(price);
  };

  const getStatusBadge = (status: string) => {
    switch (status) {
      case "active":
        return <Badge className="bg-green-500/20 text-green-400 border border-green-500/30">Active</Badge>;
      case "paused":
        return <Badge className="bg-yellow-500/20 text-yellow-400 border border-yellow-500/30">Paused</Badge>;
      case "sold":
        return <Badge className="bg-gray-500/20 text-gray-400 border border-gray-500/30">Sold Out</Badge>;
      default:
        return <Badge variant="secondary">{status}</Badge>;
    }
  };

  const filteredListings = listings.filter((listing) => {
    const matchesSearch = listing.title.toLowerCase().includes(search.toLowerCase());
    const matchesStatus = statusFilter === "all" || listing.status === statusFilter;
    return matchesSearch && matchesStatus;
  });

  return (
    <div className="min-h-screen relative">
      {/* Background */}
      <div className="fixed inset-0 -z-10">
        <div className="absolute inset-0 bg-gradient-to-br from-background via-background to-primary/5" />
        <div className="absolute inset-0 grid-overlay opacity-30" />
      </div>

      <div className="container mx-auto px-4 py-8">
        {/* Header */}
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 mb-8">
          <div>
            <div className="flex items-center gap-3 mb-2">
              <div className="h-8 w-1 bg-gradient-to-b from-primary to-accent rounded-full" />
              <h1 className="text-3xl font-bold">
                <span className="gradient-text">My Listings</span>
              </h1>
            </div>
            <p className="text-muted-foreground ml-4">Manage your marketplace listings</p>
          </div>
          <Link href="/sell/new">
            <Button className="gap-2 glow-pink">
              <Plus className="h-4 w-4" />
              Create Listing
            </Button>
          </Link>
        </div>

        {/* Stats */}
        <div className="grid grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
          {stats.map((stat, i) => (
            <Card key={i} className="bg-card/50 border-border/50">
              <CardContent className="p-4">
                <div className="flex items-center justify-between mb-2">
                  <div className="p-2 rounded-lg bg-primary/10">
                    <stat.icon className="h-5 w-5 text-primary" />
                  </div>
                  <span className="text-xs text-accent">{stat.change}</span>
                </div>
                <p className="text-2xl font-bold">{stat.value}</p>
                <p className="text-sm text-muted-foreground">{stat.label}</p>
              </CardContent>
            </Card>
          ))}
        </div>

        {/* Filters */}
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
            <Select value={statusFilter} onValueChange={setStatusFilter}>
              <SelectTrigger className="w-40 bg-card/50 border-border/50">
                <Filter className="h-4 w-4 mr-2" />
                <SelectValue placeholder="Status" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">All Status</SelectItem>
                <SelectItem value="active">Active</SelectItem>
                <SelectItem value="paused">Paused</SelectItem>
                <SelectItem value="sold">Sold Out</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </div>

        {/* Listings Table */}
        <Card className="bg-card/50 border-border/50">
          <CardContent className="p-0">
            <div className="overflow-x-auto">
              <table className="w-full">
                <thead className="border-b border-border/50">
                  <tr className="text-left text-sm text-muted-foreground">
                    <th className="p-4">Listing</th>
                    <th className="p-4">Price</th>
                    <th className="p-4">Stock</th>
                    <th className="p-4">Views</th>
                    <th className="p-4">Sold</th>
                    <th className="p-4">Status</th>
                    <th className="p-4"></th>
                  </tr>
                </thead>
                <tbody>
                  {filteredListings.map((listing) => (
                    <tr key={listing.id} className="border-b border-border/50 last:border-0 hover:bg-muted/30 transition-colors">
                      <td className="p-4">
                        <div className="flex items-center gap-3">
                          <div className="relative w-12 h-12 rounded-lg overflow-hidden bg-muted border border-border/50">
                            <Image
                              src={listing.image}
                              alt={listing.title}
                              fill
                              className="object-cover"
                            />
                          </div>
                          <div>
                            <p className="font-medium">{listing.title}</p>
                            <p className="text-sm text-muted-foreground">{listing.game}</p>
                          </div>
                        </div>
                      </td>
                      <td className="p-4 font-medium text-primary">{formatPrice(listing.price)}</td>
                      <td className="p-4">
                        <span className={listing.stock === 0 ? "text-red-400" : "text-accent"}>
                          {listing.stock}
                        </span>
                      </td>
                      <td className="p-4">
                        <div className="flex items-center gap-1 text-muted-foreground">
                          <Eye className="h-4 w-4" />
                          {listing.views.toLocaleString()}
                        </div>
                      </td>
                      <td className="p-4">
                        <div className="flex items-center gap-1 text-green-400">
                          <TrendingUp className="h-4 w-4" />
                          {listing.sold}
                        </div>
                      </td>
                      <td className="p-4">{getStatusBadge(listing.status)}</td>
                      <td className="p-4">
                        <DropdownMenu>
                          <DropdownMenuTrigger asChild>
                            <Button variant="ghost" size="icon" className="hover:bg-primary/10">
                              <MoreVertical className="h-4 w-4" />
                            </Button>
                          </DropdownMenuTrigger>
                          <DropdownMenuContent align="end" className="bg-card border-border/50">
                            <DropdownMenuItem className="gap-2">
                              <Eye className="h-4 w-4" />
                              View
                            </DropdownMenuItem>
                            <DropdownMenuItem className="gap-2">
                              <Edit className="h-4 w-4" />
                              Edit
                            </DropdownMenuItem>
                            <DropdownMenuItem className="gap-2">
                              {listing.status === "active" ? (
                                <>
                                  <EyeOff className="h-4 w-4" />
                                  Pause
                                </>
                              ) : (
                                <>
                                  <Eye className="h-4 w-4" />
                                  Activate
                                </>
                              )}
                            </DropdownMenuItem>
                            <DropdownMenuSeparator className="bg-border/50" />
                            <DropdownMenuItem className="text-red-400 gap-2">
                              <Trash2 className="h-4 w-4" />
                              Delete
                            </DropdownMenuItem>
                          </DropdownMenuContent>
                        </DropdownMenu>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            {filteredListings.length === 0 && (
              <div className="text-center py-12">
                <Package className="h-12 w-12 mx-auto text-muted-foreground/30 mb-4" />
                <p className="text-muted-foreground mb-4">No listings found</p>
                <Link href="/sell/new">
                  <Button className="gap-2">
                    <Plus className="h-4 w-4" />
                    Create your first listing
                  </Button>
                </Link>
              </div>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
