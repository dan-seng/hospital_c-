# HospitalMS — Hospital Management System

**HospitalMS** is a full-stack web application built with **ASP.NET Core Razor Pages (.NET 11)**, **Entity Framework Core 11**, and **SQLite** for managing day-to-day clinical, diagnostic, administrative, and financial operations in a hospital.

---

## Key Features

- **Role-Based Access Control (RBAC):**
  - **Admin:** Full system control across all modules, user & department access management, hospital-wide analytics, and financial billing.
  - **Department Heads / Clinical Staff** *(Pediatrics, Surgery, Cardiology, etc.)*: Department-scoped workspace showing their own unit's doctors, appointments, admissions, and patients, plus lab test ordering.
  - **Lab Supervisor:** Dedicated **Laboratory & Diagnostics** workspace to manage test orders (`Pending` → `In Progress` → `Completed`), record diagnostic results, and view patient blood group distributions.
- **Interactive Dashboards & Analytics:** Powered by **Chart.js** for department workload, billing collection rates, blood group distribution, and lab test categories.
- **Core Modules:**
  - **Patients:** Registration, demographics, blood group tracking, and detail views.
  - **Appointments & Admissions:** Visit scheduling, ward/room tracking, and discharge management.
  - **Laboratory (`LabTests`):** Test ordering, status tracking, and diagnostic result entry.
  - **Doctors & Departments:** Organizational units, locations, assigned staff, and clinicians.
  - **Billing & Reports:** Charge tracking, partial/full payment status (`Paid`, `Partial`, `Unpaid`) in **ETB**, and printable operational summaries.
  - **Users & Access:** Staff account creation, role assignment, department linking, and password hashing (`PasswordHasher<User>`).

---

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| Framework | ASP.NET Core Razor Pages (`.NET 11.0`) |
| Database & ORM | SQLite (`hospital.db`) + Entity Framework Core `11.0.0` |
| Authentication | Cookie Authentication + Policy-based RBAC |
| Frontend & Charts | Bootstrap 5, Bootstrap Icons, Chart.js `4.4.7`, Custom CSS (`site.css`) |

---

## Getting Started

1. **Run the application:**
   ```bash
   dotnet run
   ```
   *(Or use `dotnet watch run` for hot reload during development.)*
2. **Open in browser:**
   - HTTP: `http://localhost:5014`
   - HTTPS (`dotnet run --launch-profile https`): `https://localhost:7213`

Migrations (`db.Database.Migrate()`) and initial seed data (`DbInitializer.Seed()`) run automatically on startup.

---

## Default Seeded Accounts

| Role / Department | Username | Password |
| :--- | :--- | :--- |
| **Admin** (Full System) | `admin` | `admin123` |
| **Department Head** (Pediatrics) | `pediatrics` | `pediatrics123` |
| **Department Head** (Surgery) | `surgery` | `surgery123` |
| **Department Head** (Cardiology) | `cardiology` | `cardiology123` |
| **Lab Supervisor** (Laboratory) | `lab` | `lab123` |

---

## Documentation

- [Application Flowchart (FLOWCHART.md)](./FLOWCHART.md)
- [Database Schema & Relationships (DATABASE.md)](./DATABASE.md)

---

## Group Members

| # | Full Name | ID | Role / Contribution |
| :-: | :--- | :--- | :--- |
| 1 | *Daniel Gidey* | *EITM/TUR181534/16* | |
| 2 | *Gedion Aschalew* | *(Member 2 ID)* | |
| 3 | *Hlawi Girmachew* | *(Member 3 ID)* | |
| 4 | *Betelhem Mekonen* | *(Member 4 ID)* | |
| 5 | *Merhawit Teum* | *(Member 5 ID)* | |
| 6 | *Meron Embayr* | *ID*| |