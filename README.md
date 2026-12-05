# Salefny (سلفني)

### Need It? Use It. Return It.

Salefny is an online platform built on the Sharing Economy model, similar to Airbnb, but focused on tools, equipment, and personal or professional assets instead of real estate. It provides a secure framework for peer-to-peer asset sharing, allowing owners to benefit from unused items while giving renters budget-friendly access to what they need.

---

## Table of Contents

1. [Project Name](#1-project-name)
2. [Project Idea](#2-project-idea)
3. [Team Members](#3-team-members)
4. [Work Plan](#4-work-plan)
5. [Work Distribution](#5-work-distribution)
6. [KPIs](#6-kpis)
7. [Instructor](#7-instructor)
8. [Project Files](#8-project-files)

---

## 1. Project Name

**Salefny (سلفني)** is Arabic for “lend me”. The name reflects the platform’s core idea: enabling people to lend and borrow useful items within a community, reducing the need for everyone to buy things they rarely use. It represents a culture of trust, sharing, and mutual benefit.

---

## 2. Project Idea

### The Problem

- Buying equipment for rare, one-time use is expensive and wasteful.
- Valuable assets may remain unused at home and generate no value.
- There is no trusted and structured way to rent items from other individuals.

### The Solution

Salefny works like Airbnb, but for tools, cameras, party supplies, camping gear, and other personal or professional assets instead of real estate.

The platform aims to give renters budget-friendly access to items, allow owners to generate passive income from unused assets, and provide a secure framework through identity verification, deposits, ratings, and reviews.

### How It Works

| Step | What happens |
|---|---|
| **1. List** | An owner publishes an item with photos, a daily price, a refundable deposit, a city, and available dates. |
| **2. Find** | A renter searches by keyword, category, city, and price and checks the availability calendar. |
| **3. Book** | The renter sends a booking request. The owner approves or rejects the request. |
| **4. Use & Review** | The item is handed over, used, and returned. Both sides can rate each other after completion. |

### Key Features

| Renters | Owners | Admins |
|---|---|---|
| Smart search by category, city, and price | Listing management with photos, pricing, and deposits | Identity verification |
| Interactive booking calendar | Approve or reject booking requests | User management |
| Price and deposit breakdown | Availability management | Category management |
| Ratings and reviews | Manage item listings | Analytics dashboard |

### Booking Lifecycle

`Pending` → `Approved` → `Active` → `Completed`

Other possible states include:

`Rejected` · `Cancelled` · `Disputed`

### Trust and Safety

- Identity verification before listing or booking
- Owner approval for booking requests
- Refundable security deposit
- Double-booking prevention
- Ratings and reviews
- Admin moderation of users and listings

### Technology Stack

| Layer | Technology |
|---|---|
| Frontend | HTML5, CSS3, JavaScript, Bootstrap 5, Razor Views |
| Backend | ASP.NET Core MVC (C#) |
| Data Access | Entity Framework Core |
| Database | Microsoft SQL Server |
| Authentication | ASP.NET Core Identity |
| Testing | xUnit, Moq |
| Version Control | Git and GitHub |

### Architecture

The planned solution follows a layered architecture with separation of concerns:

- **Web (Presentation):** MVC controllers, Razor views, ViewModels, and static files
- **Application:** Business services, validation, and business rules
- **Domain:** Entities and enums
- **Infrastructure:** EF Core DbContext, migrations, file storage, and email services

---

## 3. Team Members

| # | Name |
|---|---|
| 1 | Clara Maged Abdalla Makary |
| 2 | Mai Ashraf Abdallah Hassan |
| 3 | Nourhan Ramadan Hassan Hamshary |
| 4 | Shorouk Hany Mostafa Mohamed |
| 5 | Rovana Sameh Sami Sorour |

---

## 4. Work Plan

**Methodology:** Agile (Scrum-style) with one-week sprints. Each sprint is planned to end with a working increment, a review, and a retrospective. Tasks are tracked using a Kanban board with the following stages:

`Backlog` → `In Progress` → `In Review` → `Done`

| Sprint | Goal | Done When |
|---|---|---|
| **1** | **Foundation:** Solution structure, SQL Server setup, Identity with roles, seed data, and base layout | A user can register, log in, and log out; the admin account exists |
| **2** | **Verification & Profiles:** Profile page, ID upload, and admin verification queue | An admin approves an ID and the user becomes verified |
| **3** | **Listings:** Create, edit, and hide items, image upload, and categories | A verified owner publishes an item with photos |
| **4** | **Discovery:** Search, filters, sorting, paging, item details, and public profile | A guest finds an item in under three clicks |
| **5** | **Booking Core:** Availability calendar, date blocks, overlap check, and price calculation | A booking request is saved and overlapping requests are refused |
| **6** | **Booking Workflow & Reviews:** Approve, reject, cancel, handover, complete, reviews, and notifications | A full booking runs from request to review |
| **7** | **Admin & Analytics:** User and category management, moderation, and dashboard | The admin sees correct numbers and can suspend a user |
| **8** | **Hardening & Delivery:** Validation, error pages, responsive fixes, testing, demo video, and presentation | All test cases pass and the final package is submitted |

---

## 5. Work Distribution

The project's 37 features, divided between the five team members. Each feature is counted once.

| Member | Features | Count |
|---|---|---|
| **Clara Maged** (Team Lead, Project Manager & UI/UX) | Landing page and public content pages; owner request flow; admin dashboard and analytics; admin roles and manage admins; solution setup, DI and routing; project documentation; seeded admin accounts and verification flow; password reset flow | 8 |
| **Mai Ashraf** (Backend) | Email OTP second step at login; ID verification service (eKYC backend); booking service layer; booking request, price and deposit calculation; booking workflow (approve, reject, cancel, handover, complete); ratings and reviews; in-app notifications; SMS gateway for OTP | 8 |
| **Nourhan Ramadan** (Frontend & UI/UX) | Shared layout, navigation and theme; profile and edit profile; item details page; cash-on-delivery escrow correction; ID verification saved on upload; item listing create, edit and hide with photo upload; public profile page | 7 |
| **Shorouk Hany** (Database Designer) | Database schema, DbContext and 15 migrations; seed data (categories, showcase items, admin accounts); search, filters, sorting and paging query layer; availability calendar and date blocks; admin escrow ledger; admin category management; admin user management records | 7 |
| **Rovana Sameh** (QA) | Listing approval review; admin disputes management; email delivery over SMTP; payment method selection and payment simulation; login page custom validation and UX; local item images and all 27 governorates; unit tests (two xUnit suites) | 7 |
| **Total** | | **37** |

---

## 6. KPIs

| KPI | Target |
|---|---|
| Core features (FR-01 to FR-15) | All working end to end |
| Double bookings in testing | 0 |
| Time for a new tester to complete a booking | Under 5 minutes |
| Time for an owner to create a listing | Under 5 minutes |
| Time for an admin to process an ID verification | Under 1 minute |
| Main page load time | Under 3 seconds |
| Responsiveness | Mobile, tablet, and desktop |
| Final delivery | Code, documentation, demo video, and presentation delivered on time |

---

## 7. Instructor

| | |
|---|---|
| **Instructor** | Ayed Ali |
| **Programme** | DEPI Graduation Project |

Programme links:

- [Digital Egypt Pioneers Initiative (DEPI)](https://depi.gov.eg/)
- [DEPI programme page on MCIT](https://mcit.gov.eg/en/Human_Capacity/MCIT/Digital_Egypt_Pioneers_Initiative)

---

## 8. Project Files

### Current Files

- [Project Documentation](https://docs.google.com/document/d/18tkH7eESsXnJT8j5Ya_GWfg2zppu2I_ksb1NkMlsyV0/edit?usp=sharing) — Project planning, stakeholder analysis, database design, requirements, and UI/UX documentation.
- https://www.figma.com/design/Q9WvTtjg5lnYSwPpiDoJpz/Salefny?node-id=0-1&t=CI8ssyrcd3IYFKEK-1 - UI/UX Design

### Planned Project Structure
```
Salefny/
│
├── Controllers/                         # Presentation Layer (MVC Controllers)
│   ├── HomeController.cs                # Landing page, About, Contact, FAQ
│   ├── AccountController.cs             # Register, Login, Profile, eKYC upload
│   ├── ItemsController.cs               # Browse, Search, Item Details, Create/Edit Listing
│   ├── BookingsController.cs            # Rental requests, Availability calendar, My Bookings
│   ├── DisputesController.cs            # 6-Angle inspection photo studio & damage claims
│   └── AdminController.cs               # Admin Dashboard, ID verification queue, user moderation
│
├── Models/                              # Domain Layer & ViewModels
│   ├── Entities/                        [✔ DONE] Domain Entity Classes
│   │   ├── ApplicationUser.cs           # Custom User Profile (Extends IdentityUser)
│   │   ├── IdentityVerification.cs      # National ID / Passport eKYC Queue
│   │   ├── Category.cs                  # Hierarchical item categories
│   │   ├── Item.cs                      # Rentable assets with price & deposit
│   │   ├── ItemImage.cs                 # Multi-photo gallery storage
│   │   ├── AvailabilityBlock.cs         # Owner calendar blocks
│   │   ├── Booking.cs                   # Rental lifecycle & escrow snapshot
│   │   ├── Review.cs                    # Ratings and feedback
│   │   ├── Notification.cs              # In-app and email alerts
│   │   ├── FavoriteItem.cs              # Wishlist system
│   │   └── DisputeLog.cs                # 6-angle damage claims tracking
│   │
│   ├── Enums/                           [✔ DONE] Status & Constant Enums
│   │   ├── VerificationStatus.cs        # Pending, Approved, Rejected
│   │   └── BookingStatus.cs             # Pending, Approved, Active, Completed, etc.
│   │
│   └── ViewModels/                      # Data transfer objects for Razor Views
│       ├── HomeIndexViewModel.cs
│       ├── ItemSearchViewModel.cs
│       ├── BookingRequestViewModel.cs
│       └── AdminDashboardViewModel.cs
│
├── Services/                            # Application Layer (Business Logic & Rules)
│   ├── IBookingService.cs               # Interface for booking & overlap validation rules
│   ├── BookingService.cs                # Implements 3NF double-booking prevention & price calculation
│   ├── IVerificationService.cs          # Interface for eKYC & ID reviews
│   ├── VerificationService.cs           # Implements identity status updates
│   ├── IEmailService.cs                 # Interface for email notifications
│   └── EmailService.cs                  # SMTP / Test mail implementation
│
├── Data/                                # Infrastructure Layer (Database Access)
│   ├── SalefnyDbContext.cs              [✔ DONE] EF Core DbContext referencing Enums & Entities
│   └── SeedData.cs                      # Initial starter categories and admin account
│
├── Migrations/                          # EF Core Code-First Migrations
│   ├── 20261026000000_InitialCreate.cs
│   └── SalefnyDbContextModelSnapshot.cs
│
├── Views/                               # Presentation Layer (Razor Views - RTL Arabic UI)
│   ├── Home/
│   │   ├── Index.cshtml                 # Hero search box, categories, featured items
│   │   └── Privacy.cshtml
│   ├── Account/
│   │   ├── Login.cshtml
│   │   ├── Register.cshtml
│   │   ├── Profile.cshtml               # User personal info & ID verification status
│   │   └── MyListings.cshtml            # Owner's listed items & daily rates
│   ├── Items/
│   │   ├── Index.cshtml                 # Search catalog with filters (city, category, price)
│   │   ├── Details.cshtml               # Item gallery, daily price, deposit, availability calendar
│   │   └── Create.cshtml                # 6-angle initial upload studio for lenders
│   ├── Bookings/
│   │   ├── Create.cshtml                # Date picker, price breakdown, deposit summary
│   │   ├── MyBookings.cshtml            # Renter bookings grouped by status tabs
│   │   └── OwnerRequests.cshtml         # Owner incoming requests (Approve, Reject, Handover)
│   ├── Disputes/
│   │   └── InspectionStudio.cshtml      # 6-Angle photo comparison studio for damage claims
│   ├── Admin/
│   │   ├── Dashboard.cshtml             # Key numbers, charts, and platform KPIs
│   │   ├── Verifications.cshtml         # 14-digit National ID approval queue
│   │   └── Users.cshtml                 # User suspension and role management
│   └── Shared/
│       ├── _Layout.cshtml             # Main Bootstrap 5 RTL layout template
│       ├── _ValidationScriptsPartial.cshtml
│       └── Error.cshtml                 # Friendly error pages (403, 404, 500)
│
├── wwwroot/                             # Static Files & Assets
│   ├── css/
│   │   └── site.css                     # Custom styling, emerald theme variables
│   ├── js/
│   │   └── site.js                      # Client-side validation & interactive helpers
│   ├── lib/                             # Third-party client libraries (Bootstrap 5 RTL, FontAwesome)
│   └── uploads/                         # Private folder for ID documents and item photos
│
├── appsettings.json                     # Database connection strings & configuration
├── Program.cs                           # App entry point, DI container, Identity configuration
└── Salefny.csproj                       # Project file and NuGet package references
```

# Salefny

Need It? Use It. Return It.

---

## Current implementation

The working ASP.NET Core MVC application is included in this repository. See [docs/IMPLEMENTATION.md](docs/IMPLEMENTATION.md) for local setup, migrations, tests, and the end-to-end smoke test, and [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the current layer structure.
