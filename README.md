# Salefny (سلفني)
[Live URL:](http://salefny.runasp.net) 
### Need It? Use It. Return It.

Salefny is an online platform built on the Sharing Economy model, similar to Airbnb, but focused on tools, equipment, and personal or professional assets instead of real estate. It provides a secure framework for peer-to-peer asset sharing, allowing owners to benefit from unused items while giving renters budget-friendly access to what they need.

---

## Table of Contents

1. [Project Name](#1-project-name)
2. [Project Idea](#2-project-idea)
3. [Team Members](#3-team-members)
4. [Work Plan](#4-work-plan)
5. [Roles & Responsibilities](#5-Roles&Responsibilities)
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

## 5.Roles & Responsibilities

The project's features, divided between the five team members.

| Member | Features |
|---|---|
| **Clara Maged**  Landing page and public content pages; owner request flow; admin dashboard and analytics; admin roles and manage admins; solution setup, DI and routing; seeded admin accounts and verification flow; password reset flow; email OTP second step at login
| **Mai Ashraf**  ID verification service (eKYC backend); booking service layer; booking request, price and deposit calculation; booking workflow (approve, reject, cancel, handover, complete); ratings and reviews; in-app notifications; SMS gateway for OTP
| **Nourhan Ramadan**  Shared layout, navigation and theme; profile and edit profile; item details page; cash-on-delivery escrow correction; ID verification saved on upload; item listing create, edit and hide with photo upload; public profile page
| **Shorouk Hany**  Database schema, DbContext and 15 migrations; seed data (categories, showcase items, admin accounts); search, filters, sorting and paging query layer; availability calendar and date blocks; admin escrow ledger; admin category management; admin user management records
| **Rovana Sameh**  Listing approval review; admin disputes management; email delivery over SMTP; payment method selection and manual transfer verification; login page custom validation and UX; local item images and all 27 governorates; unit tests (two xUnit suites) 


---

## 6. KPIs

| KPI | Target |
|---|---|
| Core features | All working end to end |
| Double bookings in testing | 0 |
| Time for a new tester to complete a booking | Under 15 minutes |
| Time for an owner to create a listing | Under 15 minutes |
| Time for an admin to process an ID verification | Under 5 minute |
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
- [DEPI](https://mcit.gov.eg/en/Human_Capacity/MCIT/Digital_Egypt_Pioneers_Initiative)
- [YAT Learning Solutions](https://www.yatlearning.com/)
- [Project Files](https://drive.google.com/drive/folders/1HT8UHorXW0bbDJBdq9K6h00ueS59pX7b?usp=sharing)

---

## 8. Project Files

### Current Files

- [Project Documentation](https://docs.google.com/document/d/18tkH7eESsXnJT8j5Ya_GWfg2zppu2I_ksb1NkMlsyV0/edit?usp=sharing) — Project planning, stakeholder analysis, database design, requirements, and UI/UX documentation.
- https://www.figma.com/design/Q9WvTtjg5lnYSwPpiDoJpz/Salefny?node-id=0-1&t=CI8ssyrcd3IYFKEK-1 - UI/UX Design

### Planned Project Structure
```
Salefny/                                     
├── Controllers/
│   ├── AccountController.cs                    # Register/login/OTP/profile/owner-request
│   ├── AdminController.cs                      # Admin dashboard, users, listings, payments, escrow, disputes
│   ├── BookingsController.cs                   # Checkout, payment proof, booking lifecycle, owner verification
│   ├── DisputesController.cs                   # Disputes / inspection studio
│   ├── HomeController.cs                       # Landing + policy/about/contact/error pages
│   ├── ItemsController.cs                      # Browse/search/create/edit/availability
│   ├── NotificationsController.cs
│   ├── ReviewsController.cs
│   └── VerificationController.cs               # eKYC front/back upload, OCR review, OTP confirm
│
├── Data/
│   └── SalefnyDbContext.cs                     # EF Core DbContext + model configuration
│
├── Models/
│   ├── Entities/
│   │   ├── ApplicationUser.cs
│   │   ├── Item.cs / ItemImage.cs / Category.cs / FavoriteItem.cs / AvailabilityBlock.cs
│   │   ├── Booking.cs / BookingInspection.cs
│   │   ├── EscrowTransaction.cs / DisputeLog.cs
│   │   ├── IdentityVerification.cs
│   │   ├── OwnerRequest.cs / OwnerRequestImage.cs
│   │   ├── Notification.cs / Review.cs
│   ├── Enums/
│   │   ├── AppRoles.cs
│   │   ├── BookingStatus.cs / DepositStatus.cs / EscrowTransactionType.cs
│   │   ├── ListingApprovalStatus.cs / OwnerRequestStatus.cs
│   │   ├── VerificationStatus.cs / PaymentVerificationStatus.cs / InspectionStage.cs
│   ├── Options/
│   │   ├── EmailOptions.cs
│   │   └── SmsGatewayOptions.cs                # SMS Misr / Twilio config
│   ├── ViewModels/                             # Admin*, Booking, Home, ItemSearch, Verification, OwnerRequest...
│   └── ErrorViewModel.cs
│
├── Services/
│   ├── BookingServicecs.cs / IBookingServicecs.cs
│   ├── VerificationService.cs / IVerificationService.cs
│   ├── EscrowService.cs
│   ├── RatingService.cs
│   ├── NotificationService.cs
│   ├── EmailService.cs / SmtpEmailSender.cs / IEmailSender.cs / IEmailService.cs
│   ├── SmsGatewaySender.cs / ISmsSender.cs     # Real SMS gateway (SMS Misr/Twilio)
│   ├── SmsPhoneNumber.cs / EgyptianSmsSender.cs
│   ├── EgyptianNationalId.cs                   # National ID parse/validation
│   ├── IdentityNameMatcher.cs                  # Arabic/Latin name matching
│   ├── OtpNormalizer.cs
│   ├── PaymentProofValidator.cs                # Wallet/InstaPay/receipt validation
│   ├── ImageUploadRules.cs
│   └── BusinessRules.cs
│
├── Views/
│   ├── Account/        (Login, Register, LoginOtp, Forgot/ResetPassword, Profile, EditProfile,
│   │                    PublicProfile, MyListings, OwnerRequest, ConfirmEmail, AccessDenied)
│   ├── Admin/          (Dashboard, Users, ManageAdmins, Categories, ListingReviews,
│   │                    Verifications, Payments, EscrowLedger, Disputes, OwnerRequests)
│   ├── Bookings/       (Create, Details, MyBookings, OwnerRequests)
│   ├── Disputes/       (InspectionStudio)
│   ├── Home/           (Index, About, Contact, Privacy, Terms, EscrowPolicy, Error)
│   ├── Items/          (Index, Details, Create, Edit, ManageAvailability, _Reviews)
│   ├── Notifications/  (Index)
│   ├── Reviews/        (Create)
│   ├── Verification/   (Verify, ConfirmOtp)
│   └── Shared/         (_Layout, _AdminLayout, _AccountNav, _Theme*, _ValidationScriptsPartial, Error)
│
├── Migrations/                                 # EF Core migrations + SalefnyDbContextModelSnapshot.cs
│   ├── 20261121154203_InitialCreate
│   ├── ... (categories/showcase/booking/roles/approval/ratings/owner-request/full-spec fixes)
│   └── 20261210160648_AddDocumentBackAndPaymentVerification   (latest)
│
├── Tests/
│   ├── SalefnyMVC.Tests/                       # xUnit tests
│   │   ├── BusinessRulesTests.cs
│   │   ├── EgyptianNationalIdTests.cs
│   │   ├── PaymentProofValidatorTests.cs
│   │   ├── NotificationServiceMockTests.cs
│   │   └── SalefnyMVC.Tests.csproj
│   └── IdScanHarness/                          # OCR/ID-scan browser harness (node scripts, baseline)
│
├── wwwroot/
│   ├── css/site.css
│   ├── images/demo/<101-120>/angle-1..6.jpg    # Seeded demo listing images
│   ├── images/                                 # Static/UI images
│   ├── uploads/                                # Runtime upload target (ID/receipt/profile images; writable)
│   └── favicon.ico
│
├── docs/
│   └── IMPLEMENTATION.md
├── Properties/launchSettings.json              # Local profile: http://localhost:5013
├── Program.cs                                  # Startup: DI, Identity, EF/SQL Server, SMS/email, pipeline
├── appsettings.json                            # ConnectionStrings, Email, SmsGateway (no secrets committed)
├── appsettings.Development.json
├── SalefnyMVC.csproj                           # .NET 10 (net10.0), ASP.NET Core MVC + EF Core + Identity
├── SalefnyMVC.slnx
├── README.md
└── .gitignore
```

# Salefny

Need It? Use It. Return It.

---

## Current implementation

The working ASP.NET Core MVC application is included in this repository. See [docs/IMPLEMENTATION.md](docs/IMPLEMENTATION.md) for local setup, migrations, tests, and the end-to-end smoke test, and [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the current layer structure.
