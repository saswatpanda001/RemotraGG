"use client";

import { useState } from "react";
import {
  Wallet,
  ArrowUpRight,
  ArrowDownLeft,
  Plus,
  CreditCard,
  Building2,
  Bitcoin,
  Clock,
  CheckCircle,
  XCircle,
  Copy,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

const transactions = [
  { id: 1, type: "credit", description: "Payment received - ORD-001", amount: 135000, date: "2024-01-15", status: "completed" },
  { id: 2, type: "debit", description: "Withdrawal to BCA", amount: 500000, date: "2024-01-14", status: "completed" },
  { id: 3, type: "credit", description: "Payment received - ORD-002", amount: 225000, date: "2024-01-13", status: "completed" },
  { id: 4, type: "debit", description: "Withdrawal to GoPay", amount: 200000, date: "2024-01-12", status: "pending" },
  { id: 5, type: "credit", description: "Refund - ORD-003", amount: 45000, date: "2024-01-11", status: "completed" },
  { id: 6, type: "credit", description: "Payment received - ORD-004", amount: 450000, date: "2024-01-10", status: "completed" },
];

const withdrawalMethods = [
  { id: "bank", name: "Bank Transfer", icon: Building2, fee: "Free", time: "1-2 business days" },
  { id: "ewallet", name: "E-Wallet (GoPay/OVO)", icon: Wallet, fee: "Rp 2,500", time: "Instant" },
  { id: "crypto", name: "USDT (TRC20)", icon: Bitcoin, fee: "1 USDT", time: "10-30 minutes" },
];

export default function WalletPage() {
  const [activeTab, setActiveTab] = useState("overview");
  const [withdrawAmount, setWithdrawAmount] = useState("");
  const [withdrawMethod, setWithdrawMethod] = useState("");

  const balance = 2350000;
  const pendingBalance = 450000;
  const totalEarnings = 12500000;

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
        return <Badge className="bg-green-500/20 text-green-400 border border-green-500/30 gap-1"><CheckCircle className="h-3 w-3" />Completed</Badge>;
      case "pending":
        return <Badge className="bg-yellow-500/20 text-yellow-400 border border-yellow-500/30 gap-1"><Clock className="h-3 w-3" />Pending</Badge>;
      case "failed":
        return <Badge className="bg-red-500/20 text-red-400 border border-red-500/30 gap-1"><XCircle className="h-3 w-3" />Failed</Badge>;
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
        <div className="mb-8">
          <div className="flex items-center gap-3 mb-2">
            <div className="h-8 w-1 bg-gradient-to-b from-primary to-accent rounded-full" />
            <Wallet className="h-6 w-6 text-primary" />
            <h1 className="text-3xl font-bold">
              <span className="gradient-text">Wallet</span>
            </h1>
          </div>
          <p className="text-muted-foreground ml-4">Manage your funds and transactions</p>
        </div>

        {/* Balance Cards */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mb-8">
          <Card className="bg-gradient-to-br from-primary/20 to-primary/5 border-primary/30">
            <CardContent className="p-6">
              <div className="flex items-center gap-2 text-muted-foreground mb-2">
                <Wallet className="h-5 w-5 text-primary" />
                <span>Available Balance</span>
              </div>
              <p className="text-3xl font-bold gradient-text">{formatPrice(balance)}</p>
              <div className="flex gap-2 mt-4">
                <Dialog>
                  <DialogTrigger asChild>
                    <Button size="sm" className="gap-1 glow-pink">
                      <ArrowUpRight className="h-4 w-4" />
                      Withdraw
                    </Button>
                  </DialogTrigger>
                  <DialogContent className="bg-card border-border/50">
                    <DialogHeader>
                      <DialogTitle className="gradient-text">Withdraw Funds</DialogTitle>
                      <DialogDescription>
                        Choose a withdrawal method and enter the amount
                      </DialogDescription>
                    </DialogHeader>
                    <div className="space-y-4 py-4">
                      <div className="space-y-2">
                        <Label>Withdrawal Method</Label>
                        <Select value={withdrawMethod} onValueChange={setWithdrawMethod}>
                          <SelectTrigger className="bg-card/50 border-border/50">
                            <SelectValue placeholder="Select method" />
                          </SelectTrigger>
                          <SelectContent>
                            {withdrawalMethods.map((method) => (
                              <SelectItem key={method.id} value={method.id}>
                                <div className="flex items-center gap-2">
                                  <method.icon className="h-4 w-4" />
                                  <span>{method.name}</span>
                                  <span className="text-xs text-muted-foreground">({method.fee})</span>
                                </div>
                              </SelectItem>
                            ))}
                          </SelectContent>
                        </Select>
                      </div>
                      <div className="space-y-2">
                        <Label>Amount</Label>
                        <Input
                          type="number"
                          placeholder="Enter amount"
                          value={withdrawAmount}
                          onChange={(e) => setWithdrawAmount(e.target.value)}
                          className="bg-card/50 border-border/50"
                        />
                        <p className="text-xs text-muted-foreground">
                          Available: <span className="text-primary">{formatPrice(balance)}</span>
                        </p>
                      </div>
                      {withdrawMethod === "bank" && (
                        <div className="space-y-2">
                          <Label>Bank Account</Label>
                          <Select>
                            <SelectTrigger className="bg-card/50 border-border/50">
                              <SelectValue placeholder="Select bank account" />
                            </SelectTrigger>
                            <SelectContent>
                              <SelectItem value="bca">BCA - **** 1234</SelectItem>
                              <SelectItem value="add">+ Add new account</SelectItem>
                            </SelectContent>
                          </Select>
                        </div>
                      )}
                    </div>
                    <DialogFooter>
                      <Button className="w-full glow-pink">Confirm Withdrawal</Button>
                    </DialogFooter>
                  </DialogContent>
                </Dialog>
              </div>
            </CardContent>
          </Card>

          <Card className="bg-card/50 border-border/50">
            <CardContent className="p-6">
              <div className="flex items-center gap-2 text-muted-foreground mb-2">
                <Clock className="h-5 w-5 text-accent" />
                <span>Pending Balance</span>
              </div>
              <p className="text-3xl font-bold">{formatPrice(pendingBalance)}</p>
              <p className="text-sm text-muted-foreground mt-2">
                From <span className="text-accent">3</span> pending orders
              </p>
            </CardContent>
          </Card>

          <Card className="bg-card/50 border-border/50">
            <CardContent className="p-6">
              <div className="flex items-center gap-2 text-muted-foreground mb-2">
                <ArrowDownLeft className="h-5 w-5 text-green-400" />
                <span>Total Earnings</span>
              </div>
              <p className="text-3xl font-bold">{formatPrice(totalEarnings)}</p>
              <p className="text-sm text-green-400 mt-2">
                +12% from last month
              </p>
            </CardContent>
          </Card>
        </div>

        {/* Tabs */}
        <Tabs value={activeTab} onValueChange={setActiveTab}>
          <TabsList className="bg-card/50 border border-border/50">
            <TabsTrigger value="overview" className="data-[state=active]:bg-primary data-[state=active]:text-primary-foreground">Transactions</TabsTrigger>
            <TabsTrigger value="withdraw" className="data-[state=active]:bg-primary data-[state=active]:text-primary-foreground">Withdrawal History</TabsTrigger>
            <TabsTrigger value="settings" className="data-[state=active]:bg-primary data-[state=active]:text-primary-foreground">Payment Settings</TabsTrigger>
          </TabsList>

          <TabsContent value="overview" className="mt-6">
            <Card className="bg-card/50 border-border/50">
              <CardHeader>
                <CardTitle>Recent Transactions</CardTitle>
                <CardDescription>Your latest wallet activity</CardDescription>
              </CardHeader>
              <CardContent>
                <div className="space-y-3">
                  {transactions.map((tx) => (
                    <div key={tx.id} className="flex items-center justify-between p-4 rounded-lg border border-border/50 bg-muted/30 hover:bg-muted/50 transition-colors">
                      <div className="flex items-center gap-4">
                        <div className={`p-2 rounded-lg ${tx.type === "credit" ? "bg-green-500/10" : "bg-red-500/10"}`}>
                          {tx.type === "credit" ? (
                            <ArrowDownLeft className="h-4 w-4 text-green-400" />
                          ) : (
                            <ArrowUpRight className="h-4 w-4 text-red-400" />
                          )}
                        </div>
                        <div>
                          <p className="font-medium">{tx.description}</p>
                          <p className="text-sm text-muted-foreground">{tx.date}</p>
                        </div>
                      </div>
                      <div className="text-right">
                        <p className={`font-bold ${tx.type === "credit" ? "text-green-400" : "text-red-400"}`}>
                          {tx.type === "credit" ? "+" : "-"}{formatPrice(tx.amount)}
                        </p>
                        {getStatusBadge(tx.status)}
                      </div>
                    </div>
                  ))}
                </div>
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="withdraw" className="mt-6">
            <Card className="bg-card/50 border-border/50">
              <CardHeader>
                <CardTitle>Withdrawal History</CardTitle>
              </CardHeader>
              <CardContent>
                <div className="space-y-3">
                  {transactions.filter(tx => tx.type === "debit").map((tx) => (
                    <div key={tx.id} className="flex items-center justify-between p-4 rounded-lg border border-border/50 bg-muted/30">
                      <div className="flex items-center gap-4">
                        <div className="p-2 rounded-lg bg-muted">
                          <Building2 className="h-4 w-4 text-muted-foreground" />
                        </div>
                        <div>
                          <p className="font-medium">{tx.description}</p>
                          <p className="text-sm text-muted-foreground">{tx.date}</p>
                        </div>
                      </div>
                      <div className="text-right">
                        <p className="font-bold">{formatPrice(tx.amount)}</p>
                        {getStatusBadge(tx.status)}
                      </div>
                    </div>
                  ))}
                </div>
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="settings" className="mt-6">
            <div className="grid md:grid-cols-2 gap-6">
              <Card className="bg-card/50 border-border/50">
                <CardHeader>
                  <CardTitle>Bank Accounts</CardTitle>
                  <CardDescription>Manage your bank accounts for withdrawals</CardDescription>
                </CardHeader>
                <CardContent className="space-y-4">
                  <div className="flex items-center justify-between p-4 rounded-lg border border-border/50 bg-muted/30">
                    <div className="flex items-center gap-3">
                      <div className="p-2 rounded-lg bg-primary/10">
                        <Building2 className="h-5 w-5 text-primary" />
                      </div>
                      <div>
                        <p className="font-medium">BCA</p>
                        <p className="text-sm text-muted-foreground">**** **** **** 1234</p>
                      </div>
                    </div>
                    <Badge className="bg-primary/20 text-primary border border-primary/30">Primary</Badge>
                  </div>
                  <Button variant="outline" className="w-full gap-2 border-border/50 hover:border-primary/50">
                    <Plus className="h-4 w-4" />
                    Add Bank Account
                  </Button>
                </CardContent>
              </Card>

              <Card className="bg-card/50 border-border/50">
                <CardHeader>
                  <CardTitle>Crypto Wallets</CardTitle>
                  <CardDescription>Manage your crypto wallets for USDT withdrawals</CardDescription>
                </CardHeader>
                <CardContent className="space-y-4">
                  <div className="flex items-center justify-between p-4 rounded-lg border border-border/50 bg-muted/30">
                    <div className="flex items-center gap-3">
                      <div className="p-2 rounded-lg bg-accent/10">
                        <Bitcoin className="h-5 w-5 text-accent" />
                      </div>
                      <div>
                        <p className="font-medium">USDT (TRC20)</p>
                        <p className="text-sm text-muted-foreground font-mono">TDev...GTA</p>
                      </div>
                    </div>
                    <Button variant="ghost" size="icon" className="hover:text-primary">
                      <Copy className="h-4 w-4" />
                    </Button>
                  </div>
                  <Button variant="outline" className="w-full gap-2 border-border/50 hover:border-accent/50">
                    <Plus className="h-4 w-4" />
                    Add Crypto Wallet
                  </Button>
                </CardContent>
              </Card>
            </div>
          </TabsContent>
        </Tabs>
      </div>
    </div>
  );
}
