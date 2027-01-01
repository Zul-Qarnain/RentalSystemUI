# RentalSystemUI

A desktop rental management system built with C#, .NET 8 Windows Forms, and AntdUI. It provides role-based access for tenants, landlords, and administrators, backed by SQL Server.

![.NET 8](https://img.shields.io/badge/.NET-8.0-purple)
![Platform](https://img.shields.io/badge/Platform-Windows-blue)
![License](https://img.shields.io/badge/License-MIT-green)

## Demo video

[![Rental System UI Demo](https://img.youtube.com/vi/HIJnsWYAU9U/maxresdefault.jpg)](https://www.youtube.com/watch?v=HIJnsWYAU9U)

## Project report

For a detailed breakdown of the system architecture, features, and methodology, see the [full project report](https://docs.google.com/document/d/1RLHymf69oI8pkkPEMiH5z1ez5_wfVrDeeSP5ldxhtD4/edit?usp=sharing).

## Screenshots

<p align="center">
  <img src="Assets/signin.png" alt="Login screen" width="45%">
  <img src="Assets/signup.png" alt="Signup screen" width="45%">
</p>

## Features

- Role-based accounts: tenants, landlords, and super admins, with separate sign-up flows and email OTP verification
- Property management: landlords can add listings; tenants can search, browse, and view property details
- Booking requests: tenants submit rental requests; landlords review and respond
- Payments and refunds: in-app payment flow (SSLCommerz sandbox supported) with payment and refund lists for both roles
- Messaging between users, notifications, and property reviews
- Admin dashboard for managing users and transactions
- Settings per user, and an AI chatbot assistant (powered by Groq)
- Modern UI built with AntdUI

## Tech stack

- Language: C#
- Framework: .NET 8 (Windows Forms, `net8.0-windows10.0.18362.0`)
- UI library: [AntdUI](https://antdui.com/) 2.2.6
- Database: SQL Server via Microsoft.Data.SqlClient 6.1.3
- Configuration: DotNetEnv 3.1.1 (`.env` file)
- Email: Resend 0.2.1 (OTP verification emails)
- Password hashing: BCrypt.Net-Next 4.0.3
- JSON: Newtonsoft.Json 13.0.4

## Cross-platform app (Avalonia)

Alongside the Windows Forms app there is a cross-platform Avalonia app in `RentalSystemUI.Avalonia/` (`.NET 8`, Avalonia 11.3 + Semi.Avalonia theme). It shares the same core logic through the `RentalSystemUI.Core` class library (models, services, data access - namespaces unchanged).

- **Builds and runs on Windows, Linux and macOS**:

  ```bash
  dotnet restore RentalSystemUI.Avalonia/RentalSystemUI.Avalonia.csproj
  dotnet run --project RentalSystemUI.Avalonia/RentalSystemUI.Avalonia.csproj
  ```

- **Demo mode (free, offline)**: when no `DB_CONNECTION_STRING` is configured (no `.env`), the app runs on rich in-memory sample data and labels itself "Demo mode". Sign in with any of the demo accounts (any password works): `landlord@demo`, `tenant@demo`, `admin@demo`. Actions like approving requests or sending messages mutate only the in-memory demo data.
- **Live database**: when `DB_CONNECTION_STRING` is configured, the Avalonia app shows a clear notice that the live DB path is not yet wired (no fake data is shown). The Windows Forms app remains the full SQL Server experience.
- **Tests and CI**: `RentalSystemUI.Tests` (xUnit) covers the shared core logic; GitHub Actions builds the WinForms app on Windows and runs Core + tests on Windows/Linux/macOS. The Avalonia job activates automatically once the project exists.
- **Headless screenshots** (no display needed):

  ```bash
  dotnet run --project RentalSystemUI.Avalonia -c Release -- --screenshot <output-dir>
  ```

- NuGet packages for the Avalonia app (publishing/RID-specific assets) are prepared but not yet published to a feed - see the phase handoff notes.

## Getting started

### Prerequisites

- Windows 10 (version 1904 or later) or Windows 11 — the app targets `net8.0-windows10.0.18362.0`
- Visual Studio 2022 with the .NET desktop development workload
- .NET 8 SDK
- SQL Server (required — the app creates its database and tables automatically on first run)

### 1. Clone the repository

```bash
git clone https://github.com/Zul-Qarnain/RentalSystemUI.git
cd RentalSystemUI
```

### 2. Restore NuGet packages

Open `RentalSystemUI.sln` in Visual Studio and restore packages, or from a terminal:

```bash
dotnet restore
```

### 3. Configure environment variables

The app reads configuration from a `.env` file in the project root (it is copied to the output directory automatically). Create `.env` with at least:

```env
DB_CONNECTION_STRING=Server=localhost;Database=RentalSystemDB;Trusted_Connection=True;TrustServerCertificate=True;
```

Optional variables:

```env
RESEND_API_KEY=...            # email OTP verification
GROQ_API_KEY=...              # AI chatbot
SSLCOMMERZ_STORE_ID=...       # payment gateway (defaults to sandbox "testbox")
SSLCOMMERZ_STORE_PASSWORD=...
SSLCOMMERZ_API_URL=...
```

On startup the app connects using `DB_CONNECTION_STRING`, creates the database if it does not exist, and ensures all tables are present. SQL scripts for manual setup also live in `db/` (`create_table.sql`, `seed_admin.sql`, etc.).

### 4. Run the application

Press F5 in Visual Studio, or from a terminal on Windows:

```bash
dotnet run
```

The app starts at the login form.

## Project structure

```text
RentalSystemUI/
├── Assets/                      # Images, icons, chatbot system prompt
├── RentalSystemUI.Core/         # Shared core: Models, Services, Data, Controllers (moved here)
├── RentalSystemUI.Tests/        # xUnit tests for the shared core logic
├── RentalSystemUI.Avalonia/     # Cross-platform app (Avalonia 11 + Semi theme)
├── Forms/                       # WinForms UI screens (login, dashboards, property, payment, chatbot)
│   ├── DashboardSections/       # Tenant/landlord dashboard panels
│   └── AdminDashboardSections/  # Admin panels (users, transactions)
├── Helpers/
│   └── Styles.cs                # Central design tokens (palette, type scale, spacing, radii)
├── db/                          # SQL scripts for manual database setup
├── Program.cs                   # WinForms application entry point
├── RentalSystemUI.sln           # Original WinForms solution
└── RentalSystemUI.CrossPlatform.sln  # Core + Tests + Avalonia
```

## Design tokens

Colors, fonts, spacing (4px grid), and corner radii are centralized in `Helpers/Styles.cs`. Forms should reference these tokens instead of hardcoded values.

## Contributing

1. Fork the project
2. Create a feature branch

   ```bash
   git checkout -b feature/AmazingFeature
   ```
3. Commit changes

   ```bash
   git commit -m "Add AmazingFeature"
   ```
4. Push the branch

   ```bash
   git push origin feature/AmazingFeature
   ```
5. Open a pull request

Good first issues for new contributors: [#11](https://github.com/Zul-Qarnain/RentalSystemUI/issues/11), [#12](https://github.com/Zul-Qarnain/RentalSystemUI/issues/12), [#13](https://github.com/Zul-Qarnain/RentalSystemUI/issues/13), [#14](https://github.com/Zul-Qarnain/RentalSystemUI/issues/14), [#15](https://github.com/Zul-Qarnain/RentalSystemUI/issues/15), [#16](https://github.com/Zul-Qarnain/RentalSystemUI/issues/16).

## License

This project is licensed under the MIT License — see the `LICENSE` file.

## Development team

- Lead & main developer: [Mohammad Shihab Hossain](https://github.com/Zul-Qarnain)
- Contributor: [Sanjihan Jaman Shuchi](https://github.com/shuchi171)
- Contributor: [MD.Naimul Haque Tashin](https://github.com/Tashin90)
