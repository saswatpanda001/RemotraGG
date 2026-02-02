"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import Image from "next/image";
import {
  Upload,
  X,
  Info,
  AlertCircle,
  Loader2,
  ChevronRight,
  Zap,
  Package,
} from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Badge } from "@/components/ui/badge";
import { Switch } from "@/components/ui/switch";
import { Separator } from "@/components/ui/separator";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

const games = [
  { id: 1, name: "Mobile Legends", slug: "mobile-legends" },
  { id: 2, name: "Free Fire", slug: "free-fire" },
  { id: 3, name: "Genshin Impact", slug: "genshin-impact" },
  { id: 4, name: "PUBG Mobile", slug: "pubg-mobile" },
  { id: 5, name: "Valorant", slug: "valorant" },
  { id: 6, name: "Honkai: Star Rail", slug: "honkai-star-rail" },
];

const categories = [
  { id: "currency", name: "Currency", description: "In-game currency, diamonds, gems" },
  { id: "account", name: "Account", description: "Game accounts with progress" },
  { id: "items", name: "Items", description: "Skins, weapons, equipment" },
  { id: "service", name: "Service", description: "Boosting, coaching, leveling" },
  { id: "subscription", name: "Subscription", description: "Passes, memberships" },
];

export default function CreateListingPage() {
  const router = useRouter();
  const [isLoading, setIsLoading] = useState(false);
  const [step, setStep] = useState(1);
  const [images, setImages] = useState<string[]>([]);

  const [formData, setFormData] = useState({
    game: "",
    category: "",
    title: "",
    description: "",
    price: "",
    currency: "IDR",
    stock: "1",
    deliveryTime: "instant",
    autoDelivery: false,
    deliveryInstructions: "",
  });

  const handleImageUpload = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = e.target.files;
    if (files) {
      const newImages = Array.from(files).map(file => URL.createObjectURL(file));
      setImages([...images, ...newImages].slice(0, 5));
    }
  };

  const removeImage = (index: number) => {
    setImages(images.filter((_, i) => i !== index));
  };

  const handleSubmit = async () => {
    setIsLoading(true);
    await new Promise(resolve => setTimeout(resolve, 2000));
    setIsLoading(false);
    router.push("/sell");
  };

  const formatPrice = (price: string) => {
    const num = parseInt(price.replace(/\D/g, ""));
    if (isNaN(num)) return "";
    return new Intl.NumberFormat("id-ID").format(num);
  };

  return (
    <div className="min-h-screen relative pb-12">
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
            <Package className="h-6 w-6 text-primary" />
            <h1 className="text-3xl font-bold">
              <span className="gradient-text">Create Listing</span>
            </h1>
          </div>
          <p className="text-muted-foreground ml-4">List your item for sale on the marketplace</p>
        </div>

        {/* Progress Steps */}
        <div className="flex items-center justify-center gap-4 mb-8">
          {[1, 2, 3].map((s) => (
            <div key={s} className="flex items-center gap-2">
              <div className={`w-10 h-10 rounded-full flex items-center justify-center font-medium border-2 transition-all ${
                step >= s
                  ? "bg-primary text-primary-foreground border-primary shadow-lg shadow-primary/30"
                  : "bg-card/50 text-muted-foreground border-border/50"
              }`}>
                {s}
              </div>
              <span className={`hidden sm:inline font-medium ${step >= s ? "text-foreground" : "text-muted-foreground"}`}>
                {s === 1 ? "Details" : s === 2 ? "Pricing" : "Review"}
              </span>
              {s < 3 && <ChevronRight className="h-4 w-4 text-muted-foreground" />}
            </div>
          ))}
        </div>

        <div className="max-w-3xl mx-auto">
          {/* Step 1: Basic Details */}
          {step === 1 && (
            <Card className="bg-card/50 border-border/50">
              <CardHeader>
                <CardTitle className="gradient-text">Listing Details</CardTitle>
                <CardDescription>Provide information about your item</CardDescription>
              </CardHeader>
              <CardContent className="space-y-6">
                {/* Game Selection */}
                <div className="space-y-2">
                  <Label>Game</Label>
                  <Select value={formData.game} onValueChange={(v) => setFormData({...formData, game: v})}>
                    <SelectTrigger className="bg-card/50 border-border/50">
                      <SelectValue placeholder="Select a game" />
                    </SelectTrigger>
                    <SelectContent>
                      {games.map((game) => (
                        <SelectItem key={game.id} value={game.slug}>{game.name}</SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                {/* Category */}
                <div className="space-y-2">
                  <Label>Category</Label>
                  <div className="grid grid-cols-2 md:grid-cols-3 gap-2">
                    {categories.map((cat) => (
                      <button
                        key={cat.id}
                        type="button"
                        onClick={() => setFormData({...formData, category: cat.id})}
                        className={`p-3 rounded-lg border text-left transition-all ${
                          formData.category === cat.id
                            ? "border-primary bg-primary/10 shadow-lg shadow-primary/20"
                            : "border-border/50 bg-card/50 hover:border-primary/50"
                        }`}
                      >
                        <p className="font-medium text-sm">{cat.name}</p>
                        <p className="text-xs text-muted-foreground">{cat.description}</p>
                      </button>
                    ))}
                  </div>
                </div>

                {/* Title */}
                <div className="space-y-2">
                  <Label htmlFor="title">Title</Label>
                  <Input
                    id="title"
                    placeholder="e.g., 5000 Diamonds + Bonus"
                    value={formData.title}
                    onChange={(e) => setFormData({...formData, title: e.target.value})}
                    className="bg-card/50 border-border/50"
                  />
                  <p className="text-xs text-muted-foreground">
                    Be specific and clear about what you&apos;re selling
                  </p>
                </div>

                {/* Description */}
                <div className="space-y-2">
                  <Label htmlFor="description">Description</Label>
                  <Textarea
                    id="description"
                    placeholder="Describe your item in detail..."
                    value={formData.description}
                    onChange={(e) => setFormData({...formData, description: e.target.value})}
                    rows={6}
                    className="bg-card/50 border-border/50"
                  />
                </div>

                {/* Images */}
                <div className="space-y-2">
                  <Label>Images</Label>
                  <div className="grid grid-cols-3 md:grid-cols-5 gap-4">
                    {images.map((img, i) => (
                      <div key={i} className="relative aspect-square rounded-lg overflow-hidden border border-border/50">
                        <Image src={img} alt="" fill className="object-cover" />
                        <button
                          onClick={() => removeImage(i)}
                          className="absolute top-1 right-1 p-1 rounded-full bg-black/50 text-white hover:bg-red-500 transition-colors"
                        >
                          <X className="h-3 w-3" />
                        </button>
                      </div>
                    ))}
                    {images.length < 5 && (
                      <label className="aspect-square rounded-lg border-2 border-dashed border-border/50 flex flex-col items-center justify-center cursor-pointer hover:border-primary/50 hover:bg-primary/5 transition-all">
                        <Upload className="h-6 w-6 text-muted-foreground mb-1" />
                        <span className="text-xs text-muted-foreground">Upload</span>
                        <input
                          type="file"
                          accept="image/*"
                          multiple
                          onChange={handleImageUpload}
                          className="hidden"
                        />
                      </label>
                    )}
                  </div>
                  <p className="text-xs text-muted-foreground">
                    Upload up to 5 images. First image will be the cover.
                  </p>
                </div>

                <div className="flex justify-end">
                  <Button
                    onClick={() => setStep(2)}
                    disabled={!formData.game || !formData.category || !formData.title}
                    className="gap-2"
                  >
                    Continue
                    <ChevronRight className="h-4 w-4" />
                  </Button>
                </div>
              </CardContent>
            </Card>
          )}

          {/* Step 2: Pricing & Delivery */}
          {step === 2 && (
            <Card className="bg-card/50 border-border/50">
              <CardHeader>
                <CardTitle className="gradient-text">Pricing & Delivery</CardTitle>
                <CardDescription>Set your price and delivery options</CardDescription>
              </CardHeader>
              <CardContent className="space-y-6">
                {/* Price */}
                <div className="grid md:grid-cols-2 gap-4">
                  <div className="space-y-2">
                    <Label htmlFor="price">Price</Label>
                    <div className="relative">
                      <span className="absolute left-3 top-1/2 -translate-y-1/2 text-muted-foreground">Rp</span>
                      <Input
                        id="price"
                        placeholder="0"
                        value={formatPrice(formData.price)}
                        onChange={(e) => setFormData({...formData, price: e.target.value.replace(/\D/g, "")})}
                        className="pl-10 bg-card/50 border-border/50"
                      />
                    </div>
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="stock">Stock / Quantity</Label>
                    <Input
                      id="stock"
                      type="number"
                      min="1"
                      value={formData.stock}
                      onChange={(e) => setFormData({...formData, stock: e.target.value})}
                      className="bg-card/50 border-border/50"
                    />
                  </div>
                </div>

                {/* Delivery Time */}
                <div className="space-y-2">
                  <Label>Delivery Time</Label>
                  <Select value={formData.deliveryTime} onValueChange={(v) => setFormData({...formData, deliveryTime: v})}>
                    <SelectTrigger className="bg-card/50 border-border/50">
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="instant">Instant (0-5 minutes)</SelectItem>
                      <SelectItem value="1h">1-6 hours</SelectItem>
                      <SelectItem value="24h">1-24 hours</SelectItem>
                      <SelectItem value="3d">1-3 days</SelectItem>
                      <SelectItem value="7d">3-7 days</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Auto Delivery */}
                <div className="flex items-center justify-between p-4 rounded-lg border border-border/50 bg-card/50">
                  <div className="flex items-center gap-3">
                    <div className="p-2 rounded-lg bg-primary/10">
                      <Zap className="h-5 w-5 text-primary" />
                    </div>
                    <div>
                      <p className="font-medium">Auto Delivery</p>
                      <p className="text-sm text-muted-foreground">
                        Automatically deliver codes/keys upon payment
                      </p>
                    </div>
                  </div>
                  <Switch
                    checked={formData.autoDelivery}
                    onCheckedChange={(checked) => setFormData({...formData, autoDelivery: checked})}
                  />
                </div>

                {formData.autoDelivery && (
                  <div className="space-y-2">
                    <Label htmlFor="deliveryInstructions">Delivery Data</Label>
                    <Textarea
                      id="deliveryInstructions"
                      placeholder="Enter codes, keys, or instructions that will be sent to buyer..."
                      value={formData.deliveryInstructions}
                      onChange={(e) => setFormData({...formData, deliveryInstructions: e.target.value})}
                      rows={4}
                      className="bg-card/50 border-border/50"
                    />
                    <div className="flex items-start gap-2 text-sm text-muted-foreground">
                      <Info className="h-4 w-4 mt-0.5 text-accent" />
                      <p>This data will be encrypted and only revealed to the buyer after payment.</p>
                    </div>
                  </div>
                )}

                {/* Platform Fee Notice */}
                <div className="p-4 rounded-lg bg-accent/10 border border-accent/20">
                  <div className="flex items-start gap-2">
                    <AlertCircle className="h-4 w-4 mt-0.5 text-accent" />
                    <div className="text-sm">
                      <p className="font-medium">Platform Fee: 10%</p>
                      <p className="text-muted-foreground">
                        You will receive <span className="text-primary font-medium">Rp {formatPrice((parseInt(formData.price || "0") * 0.9).toString())}</span> per sale
                      </p>
                    </div>
                  </div>
                </div>

                <div className="flex justify-between">
                  <Button variant="outline" onClick={() => setStep(1)} className="border-border/50">
                    Back
                  </Button>
                  <Button onClick={() => setStep(3)} disabled={!formData.price} className="gap-2">
                    Continue
                    <ChevronRight className="h-4 w-4" />
                  </Button>
                </div>
              </CardContent>
            </Card>
          )}

          {/* Step 3: Review */}
          {step === 3 && (
            <Card className="bg-card/50 border-border/50">
              <CardHeader>
                <CardTitle className="gradient-text">Review Listing</CardTitle>
                <CardDescription>Review your listing before publishing</CardDescription>
              </CardHeader>
              <CardContent className="space-y-6">
                {/* Preview */}
                <div className="p-4 rounded-lg border border-border/50 bg-muted/30 space-y-4">
                  <div className="flex gap-4">
                    {images[0] && (
                      <div className="relative w-24 h-24 rounded-lg overflow-hidden border border-border/50">
                        <Image src={images[0]} alt="" fill className="object-cover" />
                      </div>
                    )}
                    <div className="flex-1">
                      <div className="flex gap-2 mb-2">
                        <Badge className="bg-primary/10 text-primary border border-primary/20">{formData.category}</Badge>
                        <Badge variant="outline" className="border-border/50">{formData.game}</Badge>
                      </div>
                      <h3 className="font-semibold">{formData.title}</h3>
                      <p className="text-2xl font-bold gradient-text mt-2">
                        Rp {formatPrice(formData.price)}
                      </p>
                    </div>
                  </div>
                  <Separator className="bg-border/50" />
                  <div className="grid grid-cols-2 gap-4 text-sm">
                    <div className="p-3 rounded-lg bg-card/50 border border-border/50">
                      <p className="text-muted-foreground">Stock</p>
                      <p className="font-medium text-accent">{formData.stock}</p>
                    </div>
                    <div className="p-3 rounded-lg bg-card/50 border border-border/50">
                      <p className="text-muted-foreground">Delivery</p>
                      <p className="font-medium">{formData.autoDelivery ? "Auto" : "Manual"}</p>
                    </div>
                  </div>
                </div>

                {/* Agreement */}
                <div className="p-4 rounded-lg bg-primary/10 border border-primary/20 text-sm">
                  <p>
                    By publishing this listing, you agree to our{" "}
                    <a href="/terms" className="text-primary underline">Terms of Service</a> and{" "}
                    <a href="/seller-guidelines" className="text-primary underline">Seller Guidelines</a>.
                  </p>
                </div>

                <div className="flex justify-between">
                  <Button variant="outline" onClick={() => setStep(2)} className="border-border/50">
                    Back
                  </Button>
                  <Button onClick={handleSubmit} disabled={isLoading} className="gap-2 glow-pink">
                    {isLoading ? (
                      <>
                        <Loader2 className="h-4 w-4 animate-spin" />
                        Publishing...
                      </>
                    ) : (
                      <>
                        <Zap className="h-4 w-4" />
                        Publish Listing
                      </>
                    )}
                  </Button>
                </div>
              </CardContent>
            </Card>
          )}
        </div>
      </div>
    </div>
  );
}
