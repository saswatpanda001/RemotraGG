"use client";

import { useState } from "react";
import Link from "next/link";
import {
  Package,
  Wallet,
  ShoppingCart,
  TrendingUp,
  Clock,
  ArrowUpRight,
  ArrowDownRight,
  Plus,
  Eye,
  LayoutDashboard,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { Badge } from "@/components/ui/badge";
import { useAuthStore } from "@/stores/auth-store";

const stats = [
  { label: "Total Sales", value: "Rp 12.5M", change: "+12%", icon: TrendingUp, positive: true },
  { label: "Active Listings", value: "24", change: "+3", icon: Package, positive: true },
  { label: "Pending Orders", value: "5", change: "-2", icon: Clock, positive: false },
  { label: "Wallet Balance", value: "Rp 2.3M", change: "+8%", icon: Wallet, positive: true },
];

const recentOrders = [
  { id: "ORD-001", item: "5000 Diamonds", buyer: "Gamer123", amount: 150000, status: "completed", time: "2 hours ago" },
  { id: "ORD-002", item: "Mythic Account", buyer: "ProPlayer", amount: 2500000, status: "pending", time: "5 hours ago" },
  { id: "ORD-003", item: "Weekly Pass", buyer: "MLFan", amount: 45000, status: "delivered", time: "1 day ago" },
  { id: "ORD-004", item: "Rank Boost", buyer: "NoobSlayer", amount: 500000, status: "in_progress", time: "2 days ago" },
];

const recentListings = [
  { id: 1, title: "5000 Diamonds + Bonus", views: 234, orders: 12, stock: 99, status: "active" },
  { id: 2, title: "Starlight Membership", views: 156, orders: 8, stock: 50, status: "active" },
  { id: 3, title: "Mythic Account - 50 Heroes", views: 89, orders: 1, stock: 1, status: "sold" },
];

export default function DashboardPage() {
  const { user } = useAuthStore();

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      minimumFractionDigits: 0,
    }).format(price);
  };

  const getStatusBadge = (status: string) => {
    switch (status) {
      case "completed":
        return <Badge className="bg-green-500/20 text-green-400 border border-green-500/30">Completed</Badge>;
      case "pending":
        return <Badge className="bg-yellow-500/20 text-yellow-400 border border-yellow-500/30">Pending</Badge>;
      case "delivered":
        return <Badge className="bg-blue-500/20 text-blue-400 border border-blue-500/30">Delivered</Badge>;
      case "in_progress":
        return <Badge className="bg-purple-500/20 text-purple-400 border border-purple-500/30">In Progress</Badge>;
      case "active":
        return <Badge className="bg-green-500/20 text-green-400 border border-green-500/30">Active</Badge>;
      case "sold":
        return <Badge className="bg-gray-500/20 text-gray-400 border border-gray-500/30">Sold Out</Badge>;
      default:
        return <Badge variant="secondary">{status}</Badge>;
    }
  };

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
          <div className="flex items-center gap-4">
            <Avatar className="h-16 w-16 border-2 border-primary/30">
              <AvatarImage src={user?.avatarUrl} />
              <AvatarFallback className="text-lg bg-primary/20 text-primary">
                {user?.username?.slice(0, 2).toUpperCase() || "U"}
              </AvatarFallback>
            </Avatar>
            <div>
              <div className="flex items-center gap-2 mb-1">
                <LayoutDashboard className="h-5 w-5 text-primary" />
                <h1 className="text-2xl font-bold">
                  Welcome back, <span className="gradient-text">{user?.username || "User"}</span>!
                </h1>
              </div>
              <p className="text-muted-foreground">Here&apos;s what&apos;s happening with your store</p>
            </div>
          </div>
          <Link href="/sell/new">
            <Button className="gap-2 glow-pink">
              <Plus className="h-4 w-4" />
              New Listing
            </Button>
          </Link>
        </div>

        {/* Stats */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
          {stats.map((stat, i) => (
            <Card key={i} className="bg-card/50 border-border/50 hover:border-primary/30 transition-colors">
              <CardContent className="p-6">
                <div className="flex items-center justify-between">
                  <div className="p-2 rounded-lg bg-primary/10">
                    <stat.icon className="h-5 w-5 text-primary" />
                  </div>
                  <div className={`flex items-center gap-1 text-sm ${stat.positive ? "text-green-400" : "text-red-400"}`}>
                    {stat.positive ? <ArrowUpRight className="h-4 w-4" /> : <ArrowDownRight className="h-4 w-4" />}
                    {stat.change}
                  </div>
                </div>
                <div className="mt-4">
                  <p className="text-2xl font-bold">{stat.value}</p>
                  <p className="text-sm text-muted-foreground">{stat.label}</p>
                </div>
              </CardContent>
            </Card>
          ))}
        </div>

        {/* Main Content */}
        <div className="grid lg:grid-cols-3 gap-6">
          {/* Recent Orders */}
          <Card className="lg:col-span-2 bg-card/50 border-border/50">
            <CardHeader className="flex flex-row items-center justify-between">
              <div>
                <CardTitle>Recent Orders</CardTitle>
                <CardDescription>Your latest transactions</CardDescription>
              </div>
              <Link href="/orders">
                <Button variant="outline" size="sm" className="border-border/50 hover:border-primary/50">View All</Button>
              </Link>
            </CardHeader>
            <CardContent>
              <div className="space-y-3">
                {recentOrders.map((order) => (
                  <div key={order.id} className="flex items-center justify-between p-4 rounded-lg border border-border/50 bg-muted/30 hover:bg-muted/50 transition-colors">
                    <div className="flex items-center gap-4">
                      <div className="p-2 rounded-lg bg-primary/10">
                        <ShoppingCart className="h-4 w-4 text-primary" />
                      </div>
                      <div>
                        <p className="font-medium">{order.item}</p>
                        <p className="text-sm text-muted-foreground">
                          {order.id} • {order.buyer}
                        </p>
                      </div>
                    </div>
                    <div className="text-right">
                      <p className="font-medium text-primary">{formatPrice(order.amount)}</p>
                      <div className="flex items-center gap-2 justify-end mt-1">
                        {getStatusBadge(order.status)}
                        <span className="text-xs text-muted-foreground">{order.time}</span>
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </CardContent>
          </Card>

          {/* Quick Actions & Listings */}
          <div className="space-y-6">
            {/* Quick Actions */}
            <Card className="bg-card/50 border-border/50">
              <CardHeader>
                <CardTitle>Quick Actions</CardTitle>
              </CardHeader>
              <CardContent className="space-y-2">
                <Link href="/sell/new" className="block">
                  <Button variant="outline" className="w-full justify-start gap-2 border-border/50 hover:border-primary/50 hover:bg-primary/5">
                    <Plus className="h-4 w-4 text-primary" />
                    Create New Listing
                  </Button>
                </Link>
                <Link href="/wallet" className="block">
                  <Button variant="outline" className="w-full justify-start gap-2 border-border/50 hover:border-accent/50 hover:bg-accent/5">
                    <Wallet className="h-4 w-4 text-accent" />
                    Withdraw Funds
                  </Button>
                </Link>
                <Link href="/messages" className="block">
                  <Button variant="outline" className="w-full justify-start gap-2 border-border/50 hover:border-primary/50 hover:bg-primary/5">
                    <Package className="h-4 w-4 text-primary" />
                    View Messages
                  </Button>
                </Link>
              </CardContent>
            </Card>

            {/* Top Listings */}
            <Card className="bg-card/50 border-border/50">
              <CardHeader className="flex flex-row items-center justify-between">
                <CardTitle>Your Listings</CardTitle>
                <Link href="/sell">
                  <Button variant="ghost" size="sm" className="hover:text-primary">Manage</Button>
                </Link>
              </CardHeader>
              <CardContent className="space-y-4">
                {recentListings.map((listing) => (
                  <div key={listing.id} className="flex items-center justify-between p-3 rounded-lg border border-border/50 bg-muted/30">
                    <div className="flex-1 min-w-0">
                      <p className="font-medium truncate">{listing.title}</p>
                      <div className="flex items-center gap-3 text-xs text-muted-foreground mt-1">
                        <span className="flex items-center gap-1">
                          <Eye className="h-3 w-3" />
                          {listing.views}
                        </span>
                        <span className="flex items-center gap-1">
                          <ShoppingCart className="h-3 w-3" />
                          {listing.orders}
                        </span>
                      </div>
                    </div>
                    {getStatusBadge(listing.status)}
                  </div>
                ))}
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  );
}
