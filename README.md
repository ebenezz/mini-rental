# MiniRent – Apartment & Property Rental Management System

MiniRent is a comprehensive, full-stack rental management solution designed for real estate offices and independent agents. It streamlines the lifecycle of property management, from initial inquiry to active rental tracking, while providing a dedicated portal for tenants.

---

## 🚀 Features

### 1. Authentication & Security
- **Role-Based Access Control (RBAC)**: Distinct permissions for **Admins**, **Agents**, and **Tenants**.
- **Secure Password Recovery**: Robust two-step recovery flow with OTP verification and real SMTP email delivery via MailKit.
- **JWT-Based Auth**: Industry-standard secure sessions with BCrypt password hashing.

### 2. Multi-Role Notifications 🔔
- **Real-Time Updates**: Centralized notification system with automated triggers for all actors.
- **Tenant Alerts**: Instant notification when rental applications are approved or inquiries are answered.
- **Staff Alerts**: Admins and Agents receive real-time updates for new inquiries and system events.
- **Premium UI**: Compact, luxury-themed notification dropdown with unread badges and "mark as read" functionality.

### 3. Property & Rental Management
- **Smart Filtering**: Paginated lists with filters for status, price, bedrooms, and address.
- **Tenant Portal**: Dedicated dashboard for tenants to view their active leases and inquiry history.
- **Full Lifecycle Tracking**: Automated status transitions (Available ↔ Rented) upon rental creation or termination.
- **Audit Trails & Soft Deletes**: Enterprise-grade data integrity and historical tracking.

### 4. Dashboard & Analytics
- **Live Metrics**: Real-time stats on occupancy rates, monthly inquiries, and revenue.
- **Global Search**: Search across properties, inquiries, and rentals from a unified interface.

---

## 🛠️ Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Backend** | .NET Core 8 (ASP.NET Core Web API) |
| **Frontend** | Angular 18 (Standalone Components) |
| **Database** | MS SQL Server (EF Core) |
| **Email Service** | MailKit / MimeKit (SMTP Integration) |
| **Security** | JWT, OTP, & BCrypt |
| **Styling** | Angular Material + "Modern Luxury" Design System |

---

## 📊 Database Schema

```mermaid
erDiagram
    USER ||--o{ PROPERTY : "manages"
    USER ||--o{ NOTIFICATION : "receives"
    PROPERTY ||--o{ RENTAL_RECORD : "has"
    PROPERTY ||--o{ RENTAL_INQUIRY : "receives"
    
    USER {
        Guid Id
        string Username
        string Email
        UserRole Role
    }
    
    PROPERTY {
        Guid Id
        string Title
        decimal MonthlyRent
        PropertyStatus Status
    }
    
    NOTIFICATION {
        Guid Id
        string Title
        string Message
        bool IsRead
        DateTime CreatedAt
    }
    
    RENTAL_RECORD {
        Guid Id
        Guid TenantId
        DateTime StartDate
        bool IsActive
    }
```

---

## ⚙️ Setup Instructions

### Prerequisites
- .NET 8 SDK
- Node.js (v18+)
- SQL Server (LocalDB or Express)

### 1. Backend Setup
1. Navigate to `src/MiniRent.Backend`.
2. Update the `ConnectionStrings:DefaultConnection` in `appsettings.json`.
3. Configure your **SMTP settings** in the `Smtp` section of `appsettings.json` for email delivery.
4. Run migrations:
   ```bash
   dotnet ef database update
   dotnet run
   ```

### 2. Frontend Setup
1. Navigate to `MiniRent.Frontend`.
2. Install dependencies and start:
   ```bash
   npm install
   ng serve
   ```

---

## 🧪 Demo Steps
1. **Password Recovery**: Use the "Forgot Password" link on the login page to test the OTP flow (requires SMTP).
2. **Notifications**: Log in as a Tenant and submit an inquiry. Log in as an Admin to see the notification badge update in real-time.
3. **Tenant Portal**: Register as a Tenant to see the scoped dashboard showing only your relevant rental data.
4. **Lifecycle**: Approve a rental as an Admin and watch the property status and Tenant notifications update instantly.

---

## 💎 Design Philosophy
MiniRent utilizes a **"Modern Luxury"** design system. I have overhauled standard Material components with a curated Maroon and Gold palette, bespoke typography (Outfit/Pinyon Script), and polished glassmorphism effects to provide a premium SaaS experience.

---
**Developed by Abenezer Tewodros!**
