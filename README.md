# BalikMoSinta — PUP Lost and Found System

**BalikMoSinta** is an ASP.NET Core MVC (.NET 10) web application built with Entity Framework Core, ASP.NET Core Identity, SQL Server LocalDB, and Bootstrap 5 for reporting, browsing, and claiming lost and found items at PUP.

## Tech Stack
- **Framework:** ASP.NET Core MVC, C#, .NET 10
- **IDE:** Visual Studio 2026 (`.slnx` / `.sln`)
- **Database:** Microsoft SQL Server LocalDB (`(localdb)\mssqllocaldb`)
- **ORM:** Entity Framework Core (Code-First with migrations)
- **Authentication:** ASP.NET Core Identity (Individual Accounts, single user role)
- **UI:** Bootstrap 5 (Maroon & Gold theme) and Razor Views

## Features
- **Authentication:** User registration (Full Name, Email, Contact Number), login, logout, unique email enforcement, and failed-login lockout.
- **Found Items:** Create, browse, search by keyword, filter by category/location, view details, edit, and delete (owner-only).
- **Lost Reports:** Create, list, view details, edit, delete (owner-only), mark as `Resolved`, and view **Possible Matches** (available found items in the same category and location).
- **Image Uploads:** Up to 5 images per post (JPG, PNG, WEBP, max 5 MB each) with content validation and GUID filenames stored in `wwwroot/uploads`.
- **Claim Workflow:** Submit claims with proof, edit/withdraw pending claims, finder approve/reject review, automatic rejection of competing pending claims upon approval, and atomic status/notification updates.
- **Privacy Controls:** Proof descriptions, storage locations, and contact details are restricted to authorized parties based on claim status.
- **Dashboard & Notifications:** Home dashboard summary counts (Lost, Found, Returned), "My Posts", "My Claims", and navbar unread notification badge.

## Local Setup & Database Migrations

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2026 (with ASP.NET and web development workload)
- SQL Server LocalDB (`(localdb)\mssqllocaldb`)

### Connection String
The default connection string in `BalikMoSinta.Web/appsettings.json` targets LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BalikMoSintaDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

### Applying Migrations
From **Visual Studio Package Manager Console** (with `BalikMoSinta.Web` as startup project):
```powershell
Update-Database
```

Or from the **.NET CLI** inside `BalikMoSinta.Web`:
```powershell
dotnet ef database update
```

### Running the Application
Open the solution in Visual Studio 2026 and press **F5** (or run `dotnet run` inside `BalikMoSinta.Web`).
