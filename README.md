# Clinical Field Assignment System

A clinical field internship assignment system (מערכת שיבוץ) for **Soroka Hospital**.
The application assigns nursing and medical students to clinical units, manages units
and their coordinators, schedules clinical rotations, and produces occupancy and
summary reports. The interface is Hebrew, right‑to‑left (RTL).

## Overview

- **Student assignment** — match students to clinical units for their internships.
- **Units & coordinators** — manage clinical units and the coordinators responsible
  for them.
- **Calendar / scheduling** — plan and track clinical rotation periods.
- **Reports** — annual occupancy report, divisional report, and per‑student summary
  reports, with **Excel export**.
- **Authentication** — Windows Authentication (Negotiate); no login screen, the app
  relies on the authenticated domain user. Permission groups are configured per sector
  (medicine / nursing) in `appsettings.json`.

## Tech Stack

**Backend**
- .NET 8 (`net8.0-windows8.0`, x64), ASP.NET Core MVC (Razor)
- [Dapper](https://github.com/DapperLib/Dapper) over SQL Server — all data access goes
  through **stored procedures** (no inline SQL)
- [EPPlus](https://www.epplussoftware.com/) — Excel generation
- [NLog](https://nlog-project.org/) — logging
- [WebOptimizer](https://github.com/ligershark/WebOptimizer) — CSS/JS bundling

**Frontend**
- Bootstrap 5, jQuery + Unobtrusive AJAX
- DataTables.NET (Hebrew locale), Tempus Dominus (date pickers, Hebrew locale)
- Choices.js, SweetAlert2, Font Awesome

## Project Structure

```
ClinicalFieldAssignment.sln          # Visual Studio solution
SQLQuery95C.sql                      # Database schema script
ClinicalFieldAssignment/
├── Controllers/                     # MVC controllers (all inherit RootController)
├── DataAccess/                      # Dapper data layer, one partial class per entity
├── Models/                          # ViewModels & domain models, organized by feature
├── Views/                           # Razor views (.cshtml), one folder per controller
├── wwwroot/                         # Static assets (js/, css/, lib/, img/)
├── Program.cs                       # App startup, routing, middleware
├── appsettings.json                 # Configuration (connection string, permission groups)
├── NLog.config                      # Logging configuration
└── CLAUDE.md                        # Detailed architecture & coding conventions
```

See [`ClinicalFieldAssignment/CLAUDE.md`](ClinicalFieldAssignment/CLAUDE.md) for the
full architecture notes and naming/coding conventions (routing, data access, the
frontend init pattern, bundling, CRUD/partial‑view patterns, etc.).

## Prerequisites

- Visual Studio 2022 (or later)
- .NET 8 SDK
- SQL Server (local or remote) with a `ClinicalFieldAssignment` database

## Setup & Run

1. **Database** — create the `ClinicalFieldAssignment` database and run
   [`SQLQuery95C.sql`](SQLQuery95C.sql) against it to set up the schema and stored
   procedures.
2. **Configuration** — confirm the connection string in
   `ClinicalFieldAssignment/appsettings.json`. The default targets a local SQL Server
   instance using integrated (Windows) security:
   ```
   Data Source=localhost;Initial Catalog=ClinicalFieldAssignment;Integrated Security=True;TrustServerCertificate=True
   ```
3. **Build & run** — open `ClinicalFieldAssignment.sln` in Visual Studio and press
   **F5**. The default route is `/StudentAssignment`.

> In development, Razor runtime compilation is enabled and client libraries are served
> individually; in production WebOptimizer bundles CSS/JS into `bundle.css` /
> `bundle.js`.

## License

Proprietary — internal use only. All rights reserved.
