# Remotra.gg — Project Draft

**Document Version:** 1.0
**Date:** January 2026
**Project Type:** C2C Escrow Marketplace for Digital Game Assets

---

## Table of Contents

1. [Executive Summary](#1-executive-summary)
2. [Core Concept](#2-core-concept)
3. [Business Model & Fees](#3-business-model--fees)
4. [Seller Features](#4-seller-features)
5. [Buyer Features](#5-buyer-features)
6. [Order & Escrow System](#6-order--escrow-system)
7. [Automatic Delivery System](#7-automatic-delivery-system)
8. [Payment Methods](#8-payment-methods)
9. [Withdrawal Methods](#9-withdrawal-methods)
10. [KYC System](#10-kyc-system)
11. [Competitive Advantages](#11-competitive-advantages)
12. [Recommended Tech Stack](#12-recommended-tech-stack)
13. [Architecture Overview](#13-architecture-overview)

---

## 1. Executive Summary

**Remotra.gg** is a consumer-to-consumer (C2C) escrow marketplace designed for trading digital game assets, including in-game items, vouchers, and game accounts. The platform targets gamers in Indonesia and Southeast Asia, offering a free-to-list, flexible trading environment inspired by FunPay's successful model.

The platform differentiates itself through:
- Zero listing fees with transparent transaction-based monetization
- Robust escrow protection for both buyers and sellers
- Flexible verification tiers (KYC optional)
- Localized payment methods for the Indonesian market
- Cryptocurrency support for international and privacy-conscious users

---

## 2. Core Concept

### 2.1 Platform Identity

Remotra.gg operates as a **C2C escrow-based marketplace**. The platform does not own, source, or directly sell any items. All listings are created by independent sellers, and all transactions occur between individual users.

**Key Principles:**

| Principle | Description |
|-----------|-------------|
| **Free to Use** | No subscription fees, no listing fees. Sellers only pay when they successfully sell. |
| **Flexible** | Minimal restrictions on what can be listed. Support for various delivery methods and product types. |
| **Secure** | All payments are held in escrow until the buyer confirms receipt or the confirmation period expires. |
| **Transparent** | Clear fee structure, visible seller ratings, and open dispute resolution. |
| **Anti-Scam** | Escrow protection, KYC verification options, and administrator-mediated disputes. |

### 2.2 Target Market

- **Primary:** Indonesia
- **Secondary:** Southeast Asia (Malaysia, Philippines, Thailand, Vietnam, Singapore)
- **Demographics:** Gamers aged 16-35, active in mobile and PC gaming communities

### 2.3 Supported Product Categories

1. **Game Items** — In-game currencies, skins, weapons, characters
2. **Vouchers** — Game top-up codes, gift cards, subscription codes
3. **Game Accounts** — Pre-leveled accounts, accounts with specific items or achievements

---

## 3. Business Model & Fees

Remotra.gg generates revenue through two fee mechanisms:

### 3.1 Fee Structure

| Fee Type | Rate | Applied To | When Charged |
|----------|------|------------|--------------|
| **Transaction Fee** | 10% | Item price | Deducted from seller's earnings upon successful order completion |
| **Withdrawal Fee** | 6% | Withdrawal amount | Deducted when seller withdraws funds from their balance |

### 3.2 Fee Calculation Example

```
Item Price:                 Rp 100,000
Transaction Fee (10%):     -Rp  10,000
Seller Receives:            Rp  90,000

Withdrawal Amount:          Rp  90,000
Withdrawal Fee (6%):       -Rp   5,400
Final Payout:               Rp  84,600
```

**Effective Seller Take-Home Rate:** 84.6% of the listed price

### 3.3 Revenue Model Rationale

- **No upfront costs** lower the barrier to entry for new sellers
- **Transaction-based fees** align platform success with seller success
- **Withdrawal fees** encourage sellers to reinvest earnings within the platform ecosystem

---

## 4. Seller Features

### 4.1 Listing Management

| Feature | Specification |
|---------|---------------|
| **Maximum Active Listings** | 25 per seller account |
| **Listing Duration** | Unlimited (until sold or manually removed) |
| **Listing Boost** | Available once every 2 hours |

**Listing Boost:** Temporarily promotes the seller's listings to higher visibility positions in search results and category pages. This feature is free and designed to give active sellers regular exposure without requiring payment.

### 4.2 Order Management

Sellers have the ability to:

- **Accept Orders** — Confirm availability and proceed with delivery
- **Cancel Orders** — If the item is out of stock or unavailable, sellers may cancel the order. The buyer receives a full refund from escrow.
- **Respond to Inquiries** — Communicate with potential buyers before purchase
- **Configure Automatic Delivery** — For eligible product types (vouchers, account credentials)

### 4.3 Seller Dashboard

- Real-time sales analytics
- Order history and status tracking
- Balance and withdrawal management
- Rating and review monitoring
- Listing performance metrics

---

## 5. Buyer Features

### 5.1 Pre-Purchase Communication

Buyers can message sellers before making a purchase to:

- **Negotiate prices** — Discuss potential discounts or bundle deals
- **Ask product questions** — Clarify item specifications, delivery methods, or availability
- **Request customization** — For items that may have variations

### 5.2 Order Completion

After receiving the purchased item, buyers can:

- **Manually Confirm Completion** — Releases funds from escrow to the seller immediately
- **Auto-Confirmation** — If the buyer does not confirm within 2 days, the order is automatically marked as complete (see Section 6)

### 5.3 Ratings and Reviews

After order completion, buyers can leave:

- **Star Rating** — 1 to 5 stars
- **Written Review** — Text feedback visible on the seller's profile
- **Product-Specific Feedback** — Tags for delivery speed, accuracy, and communication

### 5.4 Dispute Resolution

Buyers may open a dispute if:

| Dispute Reason | Description |
|----------------|-------------|
| **Seller Unresponsive** | Seller fails to deliver or communicate within a reasonable timeframe |
| **Item Mismatch** | The delivered item, account, or voucher does not match the listing description |
| **Non-Delivery** | Payment confirmed but no delivery received |
| **Account Issues** | Delivered account credentials are invalid, already in use, or have been recovered by the original owner |

---

## 6. Order & Escrow System

### 6.1 Escrow Flow

```
┌─────────────────────────────────────────────────────────────────────┐
│                         ESCROW FLOW                                 │
├─────────────────────────────────────────────────────────────────────┤
│                                                                     │
│  1. BUYER PAYS ──► 2. FUNDS HELD ──► 3. SELLER DELIVERS            │
│                       IN ESCROW                                     │
│                          │                                          │
│                          ▼                                          │
│              ┌───────────────────────┐                              │
│              │   BUYER CONFIRMS OR   │                              │
│              │   2-DAY AUTO-CONFIRM  │                              │
│              └───────────┬───────────┘                              │
│                          │                                          │
│                          ▼                                          │
│              4. FUNDS RELEASED TO SELLER                            │
│                                                                     │
└─────────────────────────────────────────────────────────────────────┘
```

### 6.2 Escrow Rules

| Scenario | Outcome |
|----------|---------|
| Buyer confirms receipt | Funds released to seller immediately |
| Buyer does not confirm within 2 days | Automatic confirmation; funds released to seller |
| Buyer opens dispute before confirmation | Funds remain in escrow pending resolution |
| Dispute resolved in buyer's favor | Full refund to buyer |
| Dispute resolved in seller's favor | Funds released to seller |

### 6.3 Dispute Handling

1. **Buyer initiates dispute** via order page
2. **Both parties submit evidence** (screenshots, chat logs, delivery proof)
3. **Platform administrator reviews** the case
4. **Resolution issued** within 24-72 hours
5. **Funds distributed** according to resolution

---

## 7. Automatic Delivery System

### 7.1 Supported Product Types

Automatic delivery is available exclusively for:

| Product Type | Delivery Format |
|--------------|-----------------|
| **Vouchers** | Redemption codes delivered as plain text |
| **Game Accounts** | ID and password credentials delivered as plain text |

### 7.2 How It Works

1. Seller inputs delivery data (code or credentials) when creating the listing
2. Delivery data is encrypted and stored securely
3. Upon successful payment confirmation, the system automatically sends the delivery data to the buyer
4. Buyer receives the data instantly via the order page and email notification

### 7.3 Limitations

- **Not available for:** Physical items, in-game trades requiring manual transfer, items requiring seller interaction
- **Seller responsibility:** Ensuring delivery data is accurate and valid at the time of listing

---

## 8. Payment Methods

### 8.1 Buyer Payment Options

| Method | Type | Processing Time | Availability |
|--------|------|-----------------|--------------|
| **QRIS** | QR-based payment | Instant | Indonesia |
| **Bank Transfer** | Local Indonesian banks (BCA, Mandiri, BNI, BRI, etc.) | 1-10 minutes | Indonesia |
| **USDT (TRC20)** | Cryptocurrency | Network confirmation (~1-3 minutes) | Global |

### 8.2 Payment Flow

1. Buyer selects item and proceeds to checkout
2. Buyer chooses payment method
3. Payment gateway generates payment instructions (QR code, bank details, or wallet address)
4. Buyer completes payment
5. System confirms payment and holds funds in escrow
6. Order status updated; seller notified to deliver

---

## 9. Withdrawal Methods

### 9.1 Withdrawal Options by Verification Level

| User Type | Available Methods | Processing Delay | Minimum Withdrawal |
|-----------|-------------------|------------------|-------------------|
| **Non-KYC** | USDT (TRC20) only | 2 days | $10 equivalent |
| **KYC-Verified** | USDT (TRC20), Indonesian bank transfer | Instant | Rp 50,000 |

### 9.2 Rationale for Restrictions

- **Non-KYC delay:** The 2-day delay provides a buffer for dispute resolution and fraud prevention
- **Crypto-only for Non-KYC:** Reduces regulatory burden and enables global participation without local banking requirements
- **Instant for KYC:** Verified users have lower fraud risk, justifying faster access to funds

### 9.3 Withdrawal Process

1. Seller requests withdrawal from dashboard
2. System verifies available balance (excluding funds in active escrow)
3. Withdrawal fee (6%) is deducted
4. Funds are processed according to user's verification level
5. Seller receives confirmation and transaction details

---

## 10. KYC System

### 10.1 KYC Philosophy

KYC (Know Your Customer) verification on Remotra.gg is **optional**. The platform is designed to be accessible to users who prefer privacy while offering enhanced features to those who complete verification.

### 10.2 KYC Tiers

| Feature | Non-KYC | KYC-Verified |
|---------|---------|--------------|
| Create listings | ✓ | ✓ |
| Sell items | ✓ | ✓ |
| Maximum listings | 25 | 25 |
| Withdraw via USDT | ✓ (2-day delay) | ✓ (instant) |
| Withdraw to bank | ✗ | ✓ (instant) |
| Verified badge | ✗ | ✓ |
| Priority support | ✗ | ✓ |

### 10.3 KYC Requirements

For Indonesian users:
- Valid government-issued ID (KTP)
- Selfie with ID
- Phone number verification

For international users:
- Valid passport or national ID
- Selfie with ID
- Phone number verification

### 10.4 KYC Benefits

1. **Fiat Withdrawals** — Direct withdrawal to Indonesian bank accounts
2. **Instant Withdrawals** — No 2-day processing delay
3. **Verified Badge** — Displayed on seller profile, increasing buyer trust
4. **Priority Support** — Faster response times for disputes and inquiries

---

## 11. Competitive Advantages

### 11.1 Remotra.gg vs. Other RMT Platforms

| Feature | Remotra.gg | Typical RMT Platforms |
|---------|------------|----------------------|
| Listing fees | Free | Often paid or subscription-based |
| Transaction fee | 10% | 10-20% |
| Escrow protection | Full escrow | Varies; some have no escrow |
| Crypto withdrawals | Yes (USDT TRC20) | Rarely offered |
| KYC requirement | Optional | Often mandatory |
| Target region | Indonesia/SEA focus | Global (less localized) |
| Local payment methods | QRIS, Indonesian banks | Limited local options |
| Listing boost | Free, every 2 hours | Paid feature |

### 11.2 Key Differentiators

1. **FunPay-Style Flexibility for SEA**
   - Remotra.gg brings the free, flexible, seller-friendly model popularized by FunPay to the Indonesian and Southeast Asian markets, with localized payment methods and language support.

2. **Privacy-Respecting Design**
   - Non-KYC users can fully participate in the marketplace, with crypto withdrawals providing a viable exit path for earnings.

3. **Anti-Scam by Design**
   - Mandatory escrow, structured dispute resolution, and optional KYC verification create multiple layers of protection.

4. **Low Barrier to Entry**
   - Zero upfront costs, free listing boosts, and a simple fee structure make it easy for anyone to start selling.

5. **Local Payment Integration**
   - Native support for QRIS and Indonesian bank transfers removes friction for the primary target market.

6. **Hybrid Payment Ecosystem**
   - Supporting both fiat (local) and cryptocurrency payments accommodates diverse user preferences and enables cross-border transactions.

---

## 12. Recommended Tech Stack

### 12.1 Stack Overview

| Layer | Technology | Rationale |
|-------|------------|-----------|
| **Frontend** | Next.js 14+ (App Router) | SSR/SSG for SEO, React ecosystem, excellent DX |
| **Styling** | Tailwind CSS + shadcn/ui | Rapid development, consistent design system |
| **Backend** | Node.js with Hono | Lightweight, fast, TypeScript-native, edge-compatible |
| **Database** | PostgreSQL (via Supabase or Neon) | Relational integrity for transactions, ACID compliance |
| **ORM** | Drizzle ORM | Type-safe, performant, excellent PostgreSQL support |
| **Cache** | Redis (Upstash) | Session management, rate limiting, real-time features |
| **Real-time** | Socket.io or Ably | Chat, notifications, order status updates |
| **File Storage** | Cloudflare R2 or AWS S3 | Product images, KYC documents |
| **Authentication** | Better Auth or Lucia Auth | Flexible, self-hosted, supports multiple providers |
| **Payment Gateway** | Xendit (Indonesia) | QRIS, bank transfer, comprehensive Indonesian coverage |
| **Crypto Payments** | NOWPayments or custom USDT integration | TRC20 support, automated confirmations |
| **KYC Provider** | Veriff or Onfido | Document verification, liveness detection |
| **Email** | Resend | Transactional emails, good DX |
| **Hosting** | Vercel (frontend) + Railway/Fly.io (backend) | Scalable, SEA edge presence |
| **CDN** | Cloudflare | Global CDN, DDoS protection, SEA PoPs |
| **Monitoring** | Sentry + Axiom | Error tracking, logging, observability |
| **Queue/Jobs** | BullMQ (Redis-backed) | Withdrawal processing, auto-confirmation, notifications |

### 12.2 Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              REMOTRA.GG ARCHITECTURE                        │
└─────────────────────────────────────────────────────────────────────────────┘

                                   ┌─────────────┐
                                   │  Cloudflare │
                                   │     CDN     │
                                   └──────┬──────┘
                                          │
                    ┌─────────────────────┼─────────────────────┐
                    │                     │                     │
                    ▼                     ▼                     ▼
            ┌───────────────┐    ┌───────────────┐    ┌───────────────┐
            │   Next.js     │    │    Hono       │    │   Socket.io   │
            │   Frontend    │    │   API Server  │    │   Real-time   │
            │   (Vercel)    │    │  (Railway)    │    │   (Railway)   │
            └───────┬───────┘    └───────┬───────┘    └───────┬───────┘
                    │                    │                    │
                    └─────────┬──────────┴────────────────────┘
                              │
        ┌─────────────────────┼─────────────────────┐
        │                     │                     │
        ▼                     ▼                     ▼
┌───────────────┐    ┌───────────────┐    ┌───────────────┐
│  PostgreSQL   │    │    Redis      │    │ Cloudflare R2 │
│   (Neon)      │    │   (Upstash)   │    │   Storage     │
└───────────────┘    └───────────────┘    └───────────────┘

                    ┌─────────────────────┐
                    │   External Services │
                    ├─────────────────────┤
                    │ • Xendit (Payments) │
                    │ • NOWPayments (USDT)│
                    │ • Veriff (KYC)      │
                    │ • Resend (Email)    │
                    └─────────────────────┘
```

### 12.3 Database Schema (Core Tables)

```sql
-- Users
users (id, email, username, password_hash, kyc_status, created_at)

-- Listings
listings (id, seller_id, title, description, category, price, currency,
          delivery_type, delivery_data_encrypted, status, boosted_at, created_at)

-- Orders
orders (id, listing_id, buyer_id, seller_id, amount, fee_amount,
        escrow_status, delivery_status, auto_confirm_at, created_at)

-- Escrow
escrow_transactions (id, order_id, amount, status, released_at, created_at)

-- Withdrawals
withdrawals (id, user_id, amount, fee_amount, method, destination,
             status, scheduled_release_at, created_at)

-- Messages
messages (id, sender_id, recipient_id, order_id, content, read_at, created_at)

-- Reviews
reviews (id, order_id, reviewer_id, reviewee_id, rating, comment, created_at)

-- Disputes
disputes (id, order_id, opened_by, reason, status, resolution, resolved_at, created_at)
```

### 12.4 Key Technical Considerations

1. **Escrow Integrity**
   - Use database transactions for all escrow operations
   - Implement double-entry bookkeeping for fund tracking
   - Audit logging for all financial operations

2. **Security**
   - Encrypt sensitive delivery data (voucher codes, credentials) at rest
   - Rate limiting on all API endpoints
   - CSRF protection, secure session management
   - Input validation and sanitization

3. **Scalability**
   - Stateless API design for horizontal scaling
   - Database connection pooling
   - Background job processing for non-critical operations
   - CDN caching for static assets and frequently accessed data

4. **Compliance**
   - Data retention policies
   - GDPR-style data export/deletion capabilities
   - Transaction record keeping for potential regulatory requirements

---

## 13. Architecture Overview

### 13.1 Core Modules

```
remotra-gg/
├── apps/
│   ├── web/                    # Next.js frontend
│   │   ├── app/
│   │   │   ├── (auth)/         # Login, register, forgot password
│   │   │   ├── (dashboard)/    # Seller dashboard
│   │   │   ├── (marketplace)/  # Browse, search, product pages
│   │   │   ├── (orders)/       # Order management, disputes
│   │   │   └── (settings)/     # Profile, KYC, withdrawals
│   │   └── components/
│   │
│   └── api/                    # Hono API server
│       ├── routes/
│       │   ├── auth/
│       │   ├── listings/
│       │   ├── orders/
│       │   ├── escrow/
│       │   ├── payments/
│       │   ├── withdrawals/
│       │   ├── messages/
│       │   └── disputes/
│       ├── services/
│       ├── jobs/               # Background job handlers
│       └── middleware/
│
├── packages/
│   ├── database/               # Drizzle schema, migrations
│   ├── shared/                 # Shared types, utilities
│   └── config/                 # Shared configuration
│
└── infrastructure/
    ├── docker/
    └── terraform/              # Infrastructure as code
```

### 13.2 Development Phases

**Phase 1: MVP (8-12 weeks)**
- User authentication
- Listing creation and browsing
- Basic order flow with escrow
- Manual delivery only
- QRIS and bank transfer payments
- Basic seller dashboard

**Phase 2: Core Features (6-8 weeks)**
- Automatic delivery system
- Real-time messaging
- Ratings and reviews
- Dispute system
- Listing boost feature

**Phase 3: Advanced Features (6-8 weeks)**
- USDT payments and withdrawals
- KYC integration
- Advanced search and filtering
- Mobile-responsive optimization
- Performance optimization

**Phase 4: Scale & Polish (Ongoing)**
- Mobile app (React Native)
- Additional payment methods
- Seller analytics
- API for third-party integrations
- Regional expansion features

---

## Closing Summary

Remotra.gg is positioned to become the leading FunPay-style alternative for the Indonesian and Southeast Asian gaming community. By combining:

- **Zero-cost listing** with transparent, success-based fees
- **Robust escrow protection** that eliminates transaction anxiety
- **Flexible verification** that respects user privacy while rewarding trust
- **Localized payments** that reduce friction for the target market
- **Cryptocurrency support** that enables global participation

The platform addresses a clear market gap: the need for a trustworthy, low-friction, locally-optimized marketplace for digital game assets in a region with a massive and growing gaming population.

**Remotra.gg: Trade Freely. Play Safely.**

---

*Document prepared for internal planning purposes. Subject to revision based on market research and technical feasibility assessments.*
