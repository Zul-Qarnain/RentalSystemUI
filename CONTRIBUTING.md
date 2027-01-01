# Contributing to RentalSystemUI

## Prerequisites

- Windows with Visual Studio 2022 and the **.NET desktop development** workload
- .NET 8 SDK
- SQL Server for database-backed flows

The current solution is a .NET 8 Windows Forms application. Avalonia and a separate
demo-mode target are not part of the current solution yet, so contributions should
keep platform-specific changes inside the existing WinForms project.

## Local setup

1. Fork and clone the repository.
2. Copy `.env.example` to `.env` at the repository root.
3. Set `DB_CONNECTION_STRING` to a local SQL Server database. Keep API keys blank
   unless you are actively testing the related integration.
4. Open `RentalSystemUI.sln` in Visual Studio and restore NuGet packages.
5. Build the solution and run it with **F5**. The application initializes its
   tables on startup.

Never commit `.env`, database credentials, API keys, generated hashes, or local
   database files. Use placeholders in documentation and pull requests.

## Pull requests

Create a focused branch, describe the user-visible change, and include the checks
you ran. For UI changes, include screenshots when they clarify the result. Verify
that the solution builds before opening a pull request.
