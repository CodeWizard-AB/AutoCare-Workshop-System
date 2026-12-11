# AutoCare — Offline Vehicle Workshop & Service Management System

**Course:** Software Development Project-I `[Course Code: 2100]`  
**Institution:** Department of CSIT & CSE, Shanto-Mariam University of Creative Technology  
**Submitted By:** Anunay Argha (ID: `252061018`)  
**Submitted To:** Sazzad Hossain Bhuiyan, Lecturer, Department of CSIT  

---

## Overview

**AutoCare** is a 100% offline Windows desktop application built to replace paper registers, manual billing sheets, and disconnected inventory tracking in small and mid-sized vehicle workshops. It centralizes customer records, vehicle service history, job cards, mechanic assignments, spare-part stock deduction, automated billing, financial reports, and database backups inside a single local database with zero internet or cloud subscription dependencies.

---

## Technology Stack

* **Desktop UI Framework:** C# & WinUI 3 (Windows App SDK, `.NET 10`)
* **ORM & Data Access:** Entity Framework Core (Code-First Migrations)
* **Relational Database:** Microsoft SQL Server (`(localdb)\MSSQLLocalDB`)
* **Architecture:** Layered MVVM-inspired Service Architecture (`Models`, `Data`, `Services`, `Views`)

---

## Core Modules & Features

1. **Role-Based Authentication & Access Control (RBAC):**
   * Secure SHA-256 password hashing and session management.
   * Tailored navigation and permissions across four staff roles: **Administrator**, **Manager**, **Receptionist**, and **Mechanic**.
2. **Role-Specific Dashboards:**
   * Real-time KPI summary cards (Pending Jobs, In-Progress Jobs, Low-Stock Alerts, Collected Revenue) and active workshop queue filtered by role.
3. **Customer & Vehicle Registry:**
   * Instant search by customer name, phone number, or vehicle registration plate.
   * Multi-vehicle registration per customer and complete centralized service history tracking.
4. **Service Orders (Job Cards) & Inspection:**
   * End-to-end job lifecycle (`Pending` $\rightarrow$ `InProgress` $\rightarrow$ `Completed` $\rightarrow$ `Delivered`).
   * Mechanic assignment, inspection/diagnosis notes, labor entries, and **automatic inventory stock deduction** when spare parts are added to a job.
5. **Inventory, Suppliers & Purchase Orders:**
   * Spare-part catalog with SKU tracking, low-stock threshold alerts, supplier directory, and restock purchase orders.
6. **Automated Billing, Discounts & Payments:**
   * Error-free calculation of parts, labor, and discounts (`INV-YYYY-NNN`), partial/full payment logging (`Cash`, `Card`, `MobileBanking`), and printable receipt export.
7. **Workshop Reports & Analytics:**
   * Date-range filtered reports covering Revenue & Billing, Parts vs. Labor split, Mechanic Performance, and Inventory Valuation.
8. **Staff Administration & Database Backup:**
   * Admin user management and one-click SQL Server `.bak` database backup generation.

---

## Default Test Accounts (Pre-Seeded)

When the application launches for the first time, `DbSeeder` automatically creates the database schema and populates **15 sample records per domain** along with the following default login credentials:

| Role | Username | Password | Permissions |
| :--- | :--- | :--- | :--- |
| **Administrator** | `admin` | `admin123` | Full system control, staff accounts, reports & DB backup |
| **Manager** | `manager` | `manager123` | Customers, vehicles, service orders, inventory, billing & reports |
| **Receptionist** | `reception` | `reception123` | Front-desk customers, vehicles, service orders, invoices & payments |
| **Mechanic** | `mechanic` | `mechanic123` | Assigned job cards, inspection notes, status updates, parts & labor |

---

## Project Structure

```text
AutoCare/
├── AutoCare.sln                  # Visual Studio Solution
├── README.md                     # Project Documentation
└── AutoCare.Desktop/             # WinUI 3 Desktop Application
    ├── Models/                   # 11 EF Core Entity Models (Users, Customers, Vehicles, etc.)
    ├── Data/                     # AppDbContext & Relational DbSeeder
    ├── Migrations/               # EF Core SQL Server Schema Migrations
    ├── Services/                 # Auth, Customer, Inventory, ServiceOrder & Billing Services
    └── Views/                    # WinUI 3 XAML Pages & Code-Behind
```

---

## Setup & Running Locally

1. **Prerequisites:**
   * Windows 10/11 with **Visual Studio 2022** (or newer)
   * **Windows application development** workload (Windows App SDK)
   * **SQL Server Express LocalDB** (`(localdb)\MSSQLLocalDB`)
2. **Clone the Repository:**
   ```bash
   git clone https://github.com/AnunayArgha/AutoCare-Workshop-System.git
   ```
3. **Open & Build:**
   * Open `AutoCare.sln` in Visual Studio.
   * Ensure the launch target in the top toolbar is set to **`AutoCare.Desktop (Unpackaged)`** (or uncheck **Deploy** in `Build > Configuration Manager`).
   * Press **`Ctrl + Shift + B`** to restore NuGet packages and build the solution.
4. **Run:**
   * Press **`F5`** to launch AutoCare. The `AutoCareDb` database and sample workshop dataset will be created and seeded automatically on first launch.