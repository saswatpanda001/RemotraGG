"use client";

import { useState } from "react";
import Link from "next/link";
import Image from "next/image";

import {
  Star,
  Shield,
  Clock,
  MessageSquare,
  Heart,
  Share2,
  ChevronRight,
  Minus,
  Plus,
  Zap,
} from "lucide-react";

import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Separator } from "@/components/ui/separator";
import { Textarea } from "@/components/ui/textarea";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";

import { Label } from "@/components/ui/label";

const listing = {
  id: 1,
  title: "5000 Diamonds + 500 Bonus Diamonds",
  description: `Get 5000 Diamonds instantly delivered to your Mobile Legends account!

**What you get:**
- 5000 Diamonds
- 500 Bonus Diamonds (10% extra!)
- Instant delivery via User ID

**How it works:**
1. Provide your User ID and Server ID
2. Complete payment
3. Diamonds delivered within 5 minutes

**Note:** Make sure your User ID and Server ID are correct. We cannot refund for incorrect information.`,
  price: 150000,
  game: { name: "Mobile Legends", slug: "mobile-legends" },
  type: "Currency",
  delivery: "Instant",
  stock: 99,
  sold: 1234,
  images: [
    "/listings/mlbb-account.svg",
    "/listings/mlbb-account.svg",
    "/listings/mlbb-account.svg",
  ],
  seller: {
    id: 1,
    name: "TopUpKing",
    rating: 4.9,
    totalSales: 12345,
    responseTime: "< 5 min",
    joinedAt: "Jan 2023",
    verified: true,
    description: "Official top-up partner for Mobile Legends. Fast and reliable service!",
  },
  reviews: [
    { id: 1, user: "Buyer123", rating: 5, comment: "Super fast delivery! Got my diamonds in 2 minutes.", date: "2 days ago" },
    { id: 2, user: "GamerPro", rating: 5, comment: "Trusted seller, always reliable.", date: "1 week ago" },
    { id: 3, user: "MLFan", rating: 4, comment: "Good service, took a bit longer than expected but still great.", date: "2 weeks ago" },
  ],
};

export default function ListingDetailClient({ id }: { id: string }) {
  const [selectedImage, setSelectedImage] = useState(0);
  const [quantity, setQuantity] = useState(1);
  const [buyerNotes, setBuyerNotes] = useState("");
  const [isWishlisted, setIsWishlisted] = useState(false);

  const formatPrice = (price: number) => {
    return new Intl.NumberFormat("id-ID", {
      style: "currency",
      currency: "IDR",
      minimumFractionDigits: 0,
    }).format(price);
  };

  const totalPrice = listing.price * quantity;

  return (
    <div className="min-h-screen relative pb-24 md:pb-12">
      {/* Background */}
      <div className="fixed inset-0 -z-10">
        <div className="absolute inset-0 bg-gradient-to-br from-background via-background to-primary/5" />
        <div className="absolute inset-0 grid-overlay opacity-30" />
      </div>

      {/* Breadcrumb */}
      <div className="container mx-auto px-4 py-4">
        <nav className="flex items-center gap-2 text-sm text-muted-foreground">
          <Link href="/games" className="hover:text-primary transition-colors">Games</Link>
          <ChevronRight className="h-4 w-4" />
          <Link href={`/games/${listing.game.slug}`} className="hover:text-primary transition-colors">{listing.game.name}</Link>
          <ChevronRight className="h-4 w-4" />
          <span className="text-foreground">{listing.type}</span>
        </nav>
      </div>

      <div className="container mx-auto px-4">
        <div className="grid lg:grid-cols-3 gap-8">
          {/* Left Column - Images & Details */}
          <div className="lg:col-span-2 space-y-6">
            {/* Images */}
            <div className="space-y-4">
              <div className="relative aspect-[3/2] rounded-xl overflow-hidden border border-border/50 bg-card/50">
                <Image
                  src={listing.images[selectedImage]}
                  alt={listing.title}
                  fill
                  className="object-cover"
                />
                <div className="absolute inset-0 bg-gradient-to-t from-black/30 to-transparent" />
              </div>
              <div className="flex gap-2">
                {listing.images.map((img, i) => (
                  <button
                    key={i}
                    onClick={() => setSelectedImage(i)}
                    className={`relative w-20 h-14 rounded-lg overflow-hidden border-2 transition-all ${
                      i === selectedImage ? "border-primary shadow-lg shadow-primary/20" : "border-border/50 hover:border-primary/50"
                    }`}
                  >
                    <Image src={img} alt="" fill className="object-cover" />
                  </button>
                ))}
              </div>
            </div>

            {/* Title & Actions */}
            <div>
              <div className="flex items-start justify-between gap-4">
                <div>
                  <Badge variant="secondary" className="mb-2 bg-primary/10 text-primary border-primary/20">{listing.type}</Badge>
                  <h1 className="text-2xl font-bold gradient-text">{listing.title}</h1>
                </div>
                <div className="flex gap-2">
                  <Button
                    variant="outline"
                    size="icon"
                    onClick={() => setIsWishlisted(!isWishlisted)}
                    className="border-border/50 hover:border-primary/50"
                  >
                    <Heart className={`h-4 w-4 ${isWishlisted ? "fill-red-500 text-red-500" : ""}`} />
                  </Button>
                  <Button variant="outline" size="icon" className="border-border/50 hover:border-primary/50">
                    <Share2 className="h-4 w-4" />
                  </Button>
                </div>
              </div>
              <div className="flex items-center gap-4 mt-3 text-sm text-muted-foreground">
                <div className="flex items-center gap-1">
                  <Star className="h-4 w-4 fill-amber-400 text-amber-400" />
                  <span>{listing.seller.rating}</span>
                </div>
                <span>{listing.sold.toLocaleString()} sold</span>
                <span className="text-accent">{listing.stock} in stock</span>
              </div>
            </div>

            {/* Tabs */}
            <Tabs defaultValue="description">
              <TabsList className="bg-card/50 border border-border/50">
                <TabsTrigger value="description">Description</TabsTrigger>
                <TabsTrigger value="reviews">Reviews ({listing.reviews.length})</TabsTrigger>
              </TabsList>
              <TabsContent value="description" className="mt-4">
                <Card className="bg-card/50 border-border/50">
                  <CardContent className="p-6 prose prose-sm dark:prose-invert max-w-none">
                    <div className="whitespace-pre-wrap text-muted-foreground">{listing.description}</div>
                  </CardContent>
                </Card>
              </TabsContent>
              <TabsContent value="reviews" className="mt-4">
                <Card className="bg-card/50 border-border/50">
                  <CardContent className="p-6 space-y-4">
                    {listing.reviews.map((review) => (
                      <div key={review.id} className="pb-4 border-b border-border/50 last:border-0 last:pb-0">
                        <div className="flex items-center justify-between mb-2">
                          <div className="flex items-center gap-2">
                            <Avatar className="h-8 w-8">
                              <AvatarFallback className="bg-primary/20 text-primary text-xs">{review.user.slice(0, 2)}</AvatarFallback>
                            </Avatar>
                            <span className="font-medium">{review.user}</span>
                          </div>
                          <span className="text-sm text-muted-foreground">{review.date}</span>
                        </div>
                        <div className="flex items-center gap-1 mb-2">
                          {Array.from({ length: 5 }).map((_, i) => (
                            <Star
                              key={i}
                              className={`h-4 w-4 ${
                                i < review.rating ? "fill-amber-400 text-amber-400" : "text-muted-foreground/30"
                              }`}
                            />
                          ))}
                        </div>
                        <p className="text-sm text-muted-foreground">{review.comment}</p>
                      </div>
                    ))}
                  </CardContent>
                </Card>
              </TabsContent>
            </Tabs>
          </div>

          {/* Right Column - Purchase Card */}
          <div className="space-y-4">
            {/* Price Card */}
            <Card className="sticky top-20 bg-card/50 border-border/50 backdrop-blur-sm">
              <CardContent className="p-6 space-y-6">
                <div>
                  <p className="text-sm text-muted-foreground">Price</p>
                  <p className="text-3xl font-bold gradient-text">{formatPrice(listing.price)}</p>
                </div>

                <div className="flex items-center gap-4">
                  <div className="flex items-center gap-1 text-sm">
                    <Clock className="h-4 w-4 text-accent" />
                    <span>{listing.delivery}</span>
                  </div>
                  <div className="flex items-center gap-1 text-sm">
                    <Shield className="h-4 w-4 text-green-500" />
                    <span>Buyer Protection</span>
                  </div>
                </div>

                <Separator className="bg-border/50" />

                <div>
                  <Label className="text-muted-foreground">Quantity</Label>
                  <div className="flex items-center gap-4 mt-2">
                    <div className="flex items-center border border-border/50 rounded-lg bg-card/50">
                      <Button
                        variant="ghost"
                        size="icon"
                        onClick={() => setQuantity(Math.max(1, quantity - 1))}
                        disabled={quantity <= 1}
                        className="hover:text-primary"
                      >
                        <Minus className="h-4 w-4" />
                      </Button>
                      <span className="w-12 text-center font-medium">{quantity}</span>
                      <Button
                        variant="ghost"
                        size="icon"
                        onClick={() => setQuantity(Math.min(listing.stock, quantity + 1))}
                        disabled={quantity >= listing.stock}
                        className="hover:text-primary"
                      >
                        <Plus className="h-4 w-4" />
                      </Button>
                    </div>
                    <span className="text-sm text-muted-foreground">
                      {listing.stock} available
                    </span>
                  </div>
                </div>

                <div className="flex items-center justify-between p-3 bg-primary/10 rounded-lg border border-primary/20">
                  <span className="text-muted-foreground">Total</span>
                  <span className="text-xl font-bold text-primary">{formatPrice(totalPrice)}</span>
                </div>

                <Dialog>
                  <DialogTrigger asChild>
                    <Button className="w-full gap-2 glow-pink" size="lg">
                      <Zap className="h-4 w-4" />
                      Buy Now
                    </Button>
                  </DialogTrigger>
                  <DialogContent className="bg-card border-border/50">
                    <DialogHeader>
                      <DialogTitle className="gradient-text">Confirm Purchase</DialogTitle>
                      <DialogDescription>
                        Please provide any additional information for the seller.
                      </DialogDescription>
                    </DialogHeader>
                    <div className="space-y-4">
                      <div>
                        <Label>Notes for Seller (Optional)</Label>
                        <Textarea
                          placeholder="E.g., User ID: 123456789, Server ID: 1234"
                          value={buyerNotes}
                          onChange={(e) => setBuyerNotes(e.target.value)}
                          className="mt-2 bg-card/50 border-border/50"
                        />
                      </div>
                      <div className="p-4 bg-muted/50 rounded-lg space-y-2 border border-border/50">
                        <div className="flex justify-between text-sm">
                          <span className="text-muted-foreground">Item</span>
                          <span>{listing.title}</span>
                        </div>
                        <div className="flex justify-between text-sm">
                          <span className="text-muted-foreground">Quantity</span>
                          <span>{quantity}</span>
                        </div>
                        <Separator className="bg-border/50" />
                        <div className="flex justify-between font-bold">
                          <span>Total</span>
                          <span className="text-primary">{formatPrice(totalPrice)}</span>
                        </div>
                      </div>
                    </div>
                    <DialogFooter>
                      <Button className="w-full glow-pink" size="lg">
                        Proceed to Payment
                      </Button>
                    </DialogFooter>
                  </DialogContent>
                </Dialog>

                <Button variant="outline" className="w-full gap-2 border-border/50 hover:border-primary/50">
                  <MessageSquare className="h-4 w-4" />
                  Chat with Seller
                </Button>

                <div className="flex items-start gap-2 p-3 bg-accent/10 rounded-lg border border-accent/20 text-sm">
                  <Shield className="h-4 w-4 text-accent mt-0.5" />
                  <p className="text-muted-foreground">
                    Your payment is protected by escrow. Funds are only released to the seller after you confirm delivery.
                  </p>
                </div>
              </CardContent>
            </Card>

            {/* Seller Card */}
            <Card className="bg-card/50 border-border/50">
              <CardHeader>
                <CardTitle className="text-base">Seller Information</CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="flex items-center gap-3">
                  <Avatar className="h-12 w-12 border-2 border-primary/30">
                    <AvatarFallback className="bg-primary/20 text-primary">{listing.seller.name.slice(0, 2).toUpperCase()}</AvatarFallback>
                  </Avatar>
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-semibold">{listing.seller.name}</span>
                      {listing.seller.verified && (
                        <Shield className="h-4 w-4 text-accent" />
                      )}
                    </div>
                    <div className="flex items-center gap-2 text-sm text-muted-foreground">
                      <Star className="h-3 w-3 fill-amber-400 text-amber-400" />
                      <span>{listing.seller.rating}</span>
                      <span>•</span>
                      <span>{listing.seller.totalSales.toLocaleString()} sales</span>
                    </div>
                  </div>
                </div>

                <div className="grid grid-cols-2 gap-4 text-sm">
                  <div className="p-3 rounded-lg bg-muted/50 border border-border/50">
                    <p className="text-muted-foreground text-xs">Response Time</p>
                    <p className="font-medium text-accent">{listing.seller.responseTime}</p>
                  </div>
                  <div className="p-3 rounded-lg bg-muted/50 border border-border/50">
                    <p className="text-muted-foreground text-xs">Joined</p>
                    <p className="font-medium">{listing.seller.joinedAt}</p>
                  </div>
                </div>

                <Link href={`/sellers`}>
                  <Button variant="outline" className="w-full border-border/50 hover:border-primary/50">View Profile</Button>
                </Link>
              </CardContent>
            </Card>
          </div>
        </div>
      </div>

      {/* Mobile Fixed Bottom Bar */}
      <div className="fixed bottom-0 left-0 right-0 p-4 bg-background/95 backdrop-blur border-t border-border/50 md:hidden">
        <div className="flex items-center gap-4">
          <div>
            <p className="text-xs text-muted-foreground">Total</p>
            <p className="text-xl font-bold gradient-text">{formatPrice(totalPrice)}</p>
          </div>
          <Button className="flex-1 gap-2 glow-pink" size="lg">
            <Zap className="h-4 w-4" />
            Buy Now
          </Button>
        </div>
      </div>
    </div>
  );
}
