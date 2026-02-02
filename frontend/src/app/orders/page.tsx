"use client";

import { useState } from "react";
import Link from "next/link";
import Image from "next/image";
import {
  Search,
  Filter,
  Package,
  Clock,
  CheckCircle,
  XCircle,
  AlertCircle,
  ChevronRight,
  ShoppingBag,
} from "lucide-react";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";
import { Tabs, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

const orders = [
  {
    id: "ORD-2024-001",
    item: { title: "5000 Diamonds + Bonus", image: "/listings/mlbb-account.svg", game: "Mobile Legends" },
    seller: { name: "TopUpKing" },
    amount: 150000,
    quantity: 1,
    status: "completed",
    createdAt: "2024-01-15T10:30:00Z",
  },
  {
    id: "ORD-2024-002",
    item: { title: "Mythic Account - 50 Heroes", image: "/listings/mlbb-account.svg", game: "Mobile Legends" },
    seller: { name: "GameVault" },
    amount: 2500000,
    quantity: 1,
    status: "pending",
    createdAt: "2024-01-14T15:00:00Z",
  },
  {
    id: "ORD-2024-003",
    item: { title: "Weekly Pass Bundle", image: "/listings/mlbb-account.svg", game: "Mobile Legends" },
    seller: { name: "MLShop" },
    amount: 45000,
    quantity: 2,
    status: "delivered",
    createdAt: "2024-01-13T09:00:00Z",
  },
  {
    id: "ORD-2024-004",
    item: { title: "Rank Boost to Mythic", image: "/listings/mlbb-account.svg", game: "Mobile Legends" },
    seller: { name: "ProBooster" },
    amount: 500000,
    quantity: 1,
    status: "in_progress",
    createdAt: "2024-01-12T14:00:00Z",
  },
  {
    id: "ORD-2024-005",
    item: { title: "100 Primogems", image: "/listings/genshin-account.svg", game: "Genshin Impact" },
    seller: { name: "GenshinStore" },
    amount: 25000,
    quantity: 5,
    status: "cancelled",
    createdAt: "2024-01-11T11:00:00Z",
  },
];

const statusConfig: Record<string, { label: string; color: string; icon: React.ElementType }> = {
  pending: { label: "Pending Payment", color: "bg-yellow-500/20 text-yellow-400 border-yellow-500/30", icon: Clock },
  paid: { label: "Paid", color: "bg-blue-500/20 text-blue-400 border-blue-500/30", icon: CheckCircle },
  in_progress: { label: "In Progress", color: "bg-purple-500/20 text-purple-400 border-purple-500/30", icon: Package },
  delivered: { label: "Delivered", color: "bg-cyan-500/20 text-cyan-400 border-cyan-500/30", icon: Package },
  completed: { label: "Completed", color: "bg-green-500/20 text-green-400 border-green-500/30", icon: CheckCircle },
  cancelled: { label: "Cancelled", color: "bg-red-500/20 text-red-400 border-red-500/30", icon: XCircle },
  disputed: { label: "Disputed", color: "bg-orange-500/20 text-orange-400 border-orange-500/30", icon: AlertCircle },
};

export default function OrdersPage() {
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [activeTab, setActiveTab] = useState("purchases");

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      minimumFractionDigits: 0,
    }).format(price);
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString("id-ID", {
      year: "numeric",
      month: "short",
      day: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    });
  };

  const filteredOrders = orders.filter((order) => {
    const matchesSearch = order.item.title.toLowerCase().includes(search.toLowerCase()) ||
                          order.id.toLowerCase().includes(search.toLowerCase());
    const matchesStatus = statusFilter === "all" || order.status === statusFilter;
    return matchesSearch && matchesStatus;
  });

  const getStatusBadge = (status: string) => {
    const config = statusConfig[status] || statusConfig.pending;
    return (
      <Badge className={`gap-1 border ${config.color}`}>
        <config.icon className="h-3 w-3" />
        {config.label}
      </Badge>
    );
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
        <div className="mb-8">
          <div className="flex items-center gap-3 mb-2">
            <div className="h-8 w-1 bg-gradient-to-b from-primary to-accent rounded-full" />
            <ShoppingBag className="h-6 w-6 text-primary" />
            <h1 className="text-3xl font-bold">
              <span className="gradient-text">My Orders</span>
            </h1>
          </div>
          <p className="text-muted-foreground ml-4">Track and manage your purchases and sales</p>
        </div>

        {/* Tabs */}
        <Tabs value={activeTab} onValueChange={setActiveTab} className="mb-6">
          <TabsList className="bg-card/50 border border-border/50">
            <TabsTrigger value="purchases" className="data-[state=active]:bg-primary data-[state=active]:text-primary-foreground">My Purchases</TabsTrigger>
            <TabsTrigger value="sales" className="data-[state=active]:bg-primary data-[state=active]:text-primary-foreground">My Sales</TabsTrigger>
          </TabsList>
        </Tabs>

        {/* Filters */}
        <div className="flex flex-col md:flex-row gap-4 mb-6">
          <div className="relative flex-1 max-w-md">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input
              placeholder="Search orders..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              className="pl-10 bg-card/50 border-border/50"
            />
          </div>
          <Select value={statusFilter} onValueChange={setStatusFilter}>
            <SelectTrigger className="w-48 bg-card/50 border-border/50">
              <Filter className="h-4 w-4 mr-2" />
              <SelectValue placeholder="Filter by status" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All Status</SelectItem>
              <SelectItem value="pending">Pending</SelectItem>
              <SelectItem value="in_progress">In Progress</SelectItem>
              <SelectItem value="delivered">Delivered</SelectItem>
              <SelectItem value="completed">Completed</SelectItem>
              <SelectItem value="cancelled">Cancelled</SelectItem>
            </SelectContent>
          </Select>
        </div>

        {/* Orders List */}
        <div className="space-y-4">
          {filteredOrders.map((order) => (
            <Card key={order.id} className="overflow-hidden bg-card/50 border-border/50 hover:border-primary/30 transition-colors">
              <CardContent className="p-0">
                <div className="flex flex-col md:flex-row">
                  {/* Order Info */}
                  <div className="flex-1 p-4 md:p-6">
                    <div className="flex items-start gap-4">
                      <div className="relative w-16 h-16 rounded-lg overflow-hidden bg-muted border border-border/50 flex-shrink-0">
                        <Image
                          src={order.item.image}
                          alt={order.item.title}
                          fill
                          className="object-cover"
                        />
                      </div>
                      <div className="flex-1 min-w-0">
                        <div className="flex items-start justify-between gap-2">
                          <div>
                            <h3 className="font-semibold truncate">{order.item.title}</h3>
                            <p className="text-sm text-muted-foreground">{order.item.game}</p>
                          </div>
                          {getStatusBadge(order.status)}
                        </div>
                        <div className="flex items-center gap-4 mt-2 text-sm text-muted-foreground">
                          <span className="text-primary">{order.id}</span>
                          <span>•</span>
                          <span>Qty: {order.quantity}</span>
                          <span>•</span>
                          <span>{formatDate(order.createdAt)}</span>
                        </div>
                        <div className="flex items-center gap-2 mt-3">
                          <Avatar className="h-6 w-6 border border-primary/20">
                            <AvatarFallback className="text-xs bg-primary/20 text-primary">
                              {order.seller.name.slice(0, 2).toUpperCase()}
                            </AvatarFallback>
                          </Avatar>
                          <span className="text-sm">{order.seller.name}</span>
                        </div>
                      </div>
                    </div>
                  </div>

                  {/* Actions */}
                  <div className="flex md:flex-col items-center justify-between md:justify-center gap-4 p-4 md:p-6 border-t md:border-t-0 md:border-l border-border/50 bg-muted/30 md:w-48">
                    <div className="text-right md:text-center">
                      <p className="text-sm text-muted-foreground">Total</p>
                      <p className="text-xl font-bold gradient-text">{formatPrice(order.amount * order.quantity)}</p>
                    </div>
                    <div className="flex md:flex-col gap-2">
                      <Link href={`/orders/${order.id}`}>
                        <Button variant="outline" size="sm" className="gap-1 border-border/50 hover:border-primary/50">
                          Details
                          <ChevronRight className="h-4 w-4" />
                        </Button>
                      </Link>
                      {(order.status === "delivered" || order.status === "in_progress") && (
                        <Button size="sm" className="gap-1">
                          {order.status === "delivered" ? "Confirm Receipt" : "View Progress"}
                        </Button>
                      )}
                      {order.status === "pending" && (
                        <Button size="sm" className="gap-1 glow-pink">
                          Pay Now
                        </Button>
                      )}
                    </div>
                  </div>
                </div>
              </CardContent>
            </Card>
          ))}

          {filteredOrders.length === 0 && (
            <div className="text-center py-16">
              <Package className="h-16 w-16 mx-auto text-muted-foreground/30 mb-4" />
              <p className="text-muted-foreground mb-4">No orders found</p>
              <Link href="/marketplace">
                <Button className="glow-pink">Browse Marketplace</Button>
              </Link>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
