// User types
export interface User {
  id: string;
  username: string;
  email: string;
  phoneNumber?: string;
  avatarUrl?: string;
  bio?: string;
  isSeller: boolean;
  emailConfirmed: boolean;
  phoneNumberConfirmed: boolean;
  kycStatus: KycStatus;
  createdAt: string;
  lastSeenAt?: string;
}

export interface SellerProfile {
  id: string;
  username: string;
  avatarUrl?: string;
  bio?: string;
  rating: number;
  totalReviews: number;
  totalSales: number;
  totalListings: number;
  isOnline: boolean;
  lastSeenAt?: string;
  joinedAt: string;
  isKycVerified: boolean;
}

export interface UserStats {
  availableBalance: number;
  pendingBalance: number;
  totalOrders: number;
  pendingOrders: number;
  totalListings: number;
  activeListings: number;
  unreadMessages: number;
  openDisputes: number;
}

export type KycStatus = "NotSubmitted" | "Pending" | "Approved" | "Rejected";

// Game types
export interface Game {
  id: string;
  name: string;
  slug: string;
  description?: string;
  iconUrl?: string;
  bannerUrl?: string;
  publisher?: string;
  listingCount: number;
  isActive: boolean;
}

export interface Category {
  id: string;
  gameId: string;
  name: string;
  slug: string;
  description?: string;
  listingType: ListingType;
  listingCount: number;
  parentCategoryId?: string;
  subCategories: Category[];
}

export type ListingType = "Item" | "Currency" | "Account" | "Service" | "Boosting";

// Listing types
export interface Listing {
  id: string;
  title: string;
  description: string;
  price: number;
  currency: Currency;
  type: ListingType;
  status: ListingStatus;
  stock: number;
  soldCount: number;
  imageUrls: string[];
  deliveryType: DeliveryType;
  deliveryInstructions?: string;
  isBoosted: boolean;
  boostedAt?: string;
  createdAt: string;
  seller: {
    id: string;
    username: string;
    avatarUrl?: string;
    rating: number;
    isOnline: boolean;
  };
  game: {
    id: string;
    name: string;
    slug: string;
    iconUrl?: string;
  };
  category: {
    id: string;
    name: string;
    slug: string;
  };
}

export interface ListingSummary {
  id: string;
  title: string;
  price: number;
  currency: Currency;
  type: ListingType;
  thumbnailUrl?: string;
  stock: number;
  soldCount: number;
  sellerUsername: string;
  sellerRating: number;
  sellerIsOnline: boolean;
  gameName: string;
  gameIcon?: string;
  isBoosted: boolean;
  createdAt: string;
}

export type ListingStatus = "Draft" | "Active" | "Paused" | "Sold" | "Deleted";
export type DeliveryType = "Manual" | "Automatic";
export type Currency = "IDR" | "USDT";

// Order types
export interface Order {
  id: string;
  orderNumber: string;
  status: OrderStatus;
  quantity: number;
  amount: number;
  transactionFee: number;
  sellerEarnings: number;
  currency: Currency;
  paymentMethod: PaymentMethod;
  paymentStatus: PaymentStatus;
  paymentReference?: string;
  deliveryData?: string;
  deliveryDataViewed: boolean;
  buyerNotes?: string;
  paidAt?: string;
  deliveredAt?: string;
  completedAt?: string;
  autoConfirmAt: string;
  isAutoConfirmed: boolean;
  createdAt: string;
  updatedAt: string;
  buyer: {
    id: string;
    username: string;
    avatarUrl?: string;
  };
  seller: {
    id: string;
    username: string;
    avatarUrl?: string;
    rating: number;
  };
  listing: {
    id: string;
    title: string;
    thumbnailUrl?: string;
    gameName: string;
  };
  escrow?: {
    id: string;
    status: EscrowStatus;
    amount: number;
    heldAt?: string;
    releasedAt?: string;
  };
}

export type OrderStatus =
  | "Pending"
  | "Paid"
  | "Processing"
  | "Delivered"
  | "Completed"
  | "Cancelled"
  | "Disputed"
  | "Refunded";

export type PaymentMethod = "QRIS" | "BankTransfer" | "VirtualAccount" | "CryptoUSDT";
export type PaymentStatus = "Pending" | "Completed" | "Failed" | "Expired" | "Refunded";
export type EscrowStatus = "Pending" | "Held" | "Disputed" | "Released" | "Refunded";

// Message types
export interface Conversation {
  id: string;
  otherParticipant: {
    id: string;
    username: string;
    avatarUrl?: string;
    isOnline: boolean;
  };
  lastMessage?: string;
  lastMessageAt?: string;
  unreadCount: number;
  orderId?: string;
  listingId?: string;
}

export interface Message {
  id: string;
  content: string;
  senderId: string;
  isRead: boolean;
  attachmentUrl?: string;
  attachmentType?: string;
  createdAt: string;
}

// Review types
export interface Review {
  id: string;
  rating: number;
  comment?: string;
  sellerResponse?: string;
  respondedAt?: string;
  createdAt: string;
  reviewer: {
    id: string;
    username: string;
    avatarUrl?: string;
  };
  listing: {
    id: string;
    title: string;
    thumbnailUrl?: string;
  };
}

// Withdrawal types
export interface Withdrawal {
  id: string;
  amount: number;
  fee: number;
  netAmount: number;
  currency: Currency;
  method: WithdrawalMethod;
  status: WithdrawalStatus;
  destination: string;
  scheduledReleaseAt: string;
  completedAt?: string;
  createdAt: string;
}

export type WithdrawalMethod = "BankTransfer" | "CryptoUSDT";
export type WithdrawalStatus = "Pending" | "Processing" | "Completed" | "Failed" | "Cancelled";

// API response types
export interface ApiResponse<T> {
  data?: T;
  error?: string;
  success: boolean;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

// Auth types
export interface AuthTokens {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
}

export interface LoginRequest {
  usernameOrEmail: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  phoneNumber?: string;
}
