# PharmaCare

PharmaCare is a pharmacy staff-workflow management system covering the internal flow from prescription creation to billing, across five staff roles (Doctor, Pharmacist, Cashier, StoreKeeper, Admin). Scoped to back-office operations, not a patient-facing or multi-department hospital system.

## Screenshots

<div align="center">
  <img src="PharmaApplication/wwwroot/Images/screenshots/home.png" alt="Home Page" width="800"/>
  <br>
  <em>Home Page — entry point for staff.</em>
  <br><br>

  <img src="PharmaApplication/wwwroot/Images/screenshots/login.png" alt="Login Page" width="800"/>
  <br>
  <em>Login Page — secure access with Google OAuth support.</em>
  <br><br>

  <img src="PharmaApplication/wwwroot/Images/screenshots/register.png" alt="Register Page" width="800"/>
  <br>
  <em>Registration — new staff accounts pend Admin approval.</em>
  <br><br>

  <img src="PharmaApplication/wwwroot/Images/screenshots/admin-dashboard.png" alt="Admin Dashboard" width="800"/>
  <br>
  <em>Admin Dashboard — user governance and system-wide visibility.</em>
  <br><br>

  <img src="PharmaApplication/wwwroot/Images/screenshots/doctor-dashboard.png" alt="Doctor Dashboard" width="800"/>
  <br>
  <em>Doctor Dashboard — manage patient prescriptions efficiently.</em>
  <br><br>

  <img src="PharmaApplication/wwwroot/Images/screenshots/pharmacist-dashboard.png" alt="Pharmacist Dashboard" width="800"/>
  <br>
  <em>Pharmacist Dashboard — review and validate incoming prescriptions.</em>
  <br><br>

  <img src="PharmaApplication/wwwroot/Images/screenshots/cashier-dashboard.png" alt="Cashier Dashboard" width="800"/>
  <br>
  <em>Cashier Dashboard — handle pending payments and invoice history.</em>
  <br><br>

  <img src="PharmaApplication/wwwroot/Images/screenshots/storekeeper-dashboard.png" alt="StoreKeeper Dashboard" width="800"/>
  <br>
  <em>StoreKeeper Dashboard — inventory management with real-time stock KPIs.</em>
</div>

## Tech Stack

- **ASP.NET Core MVC** (.NET 10)
- **SQL Server** & **Entity Framework Core 10**
- **ASP.NET Core Identity** (Authentication & Role Management)
- **Razor Views** (Frontend templating)
- **Bootstrap** (UI framework)

## Role-Based Workflow

- **Doctor** creates and sends prescriptions.
- **Pharmacist** validates prescriptions.
- **Cashier** bills validated prescriptions, deducting stock.
- **StoreKeeper** manages medicines, categories, and suppliers (with low-stock alerting).
- **Admin** governs user accounts (approval workflow) and has system-wide visibility.

## Contributor Role Split

- **Backend** (architecture, business logic, database, EF Core, core controllers/services) — owned by the project owner/backend developer.
- **Frontend + Deployment** (UI/UX, Razor views, CSS, responsive design, authentication UI, frontend integration, deployment prep and deployment, frontend testing) — owned by Teja Pathipati (contributor).

## Setup / Running Locally

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd Pharmacy-Inventory-Prescription-Fulfillment-System
   ```
2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```
3. **Configure User Secrets:** 
   This project uses `dotnet user-secrets` for sensitive keys (Google OAuth Client ID/Secret, Resend API key). Ensure these are configured locally before running authentication flows.
4. **Build and Run:**
   ```bash
   dotnet build
   dotnet run --project PharmaApplication/PharmaApplication.csproj --launch-profile "http"
   ```
   Navigate to `http://localhost:5111` in your browser.

## Current Feature Status

- **Implemented and verified:** Medicine/category/supplier management with low-stock indicators, prescriptions, billing/invoicing, Forgot Password via Resend (fully tested), Google OAuth sign-in with approval workflow (regression fixed and verified), all five role-based dashboards with consistent sidebar/KPI/card design.
- **Known limitations:** The database currently has no seeded demonstration data (KPI numbers will show real zeros); mobile-responsive layout verified for Admin dashboard specifically, other four dashboards use the same responsive patterns but haven't each been individually mobile-tested.
