# KASHOP

An e-commerce REST API built with **ASP.NET Core (.NET 10)**, **Entity Framework Core** and **SQL Server**.

> 🚧 **Learning project, work in progress.**
> I'm building KASHOP while taking a backend development course with the Knowledge Academy. The goal is to practice how a real backend is structured: layered architecture, EF Core, authentication, localization and file uploads. Features are added step by step, so some parts are incomplete or will change.

---

## Features

- **Layered architecture**: Presentation (API), Business Logic and Data Access layers in separate projects
- **Generic repository** with async methods, `CancellationToken` support and filtered queries
- **Result pattern**: services return a `Result<T>` (success flag, data, error messages and an error type) instead of `bool`, `null` or tuples
- **Categories**: create, list, get by id, delete (duplicate names are rejected, and a category that still has products can't be deleted)
- **Brands**: list and add
- **Products**: create with image upload, list all
- **Multilingual content** (English and Arabic): category and product names/descriptions are stored as translations, and the response language is picked from the `Accept-Language` header
- **Image uploads** saved to `wwwroot/images` with unique file names
- **ASP.NET Core Identity** with a custom `ApplicationUser` (full name, city, street)
- **JWT authentication**: register and login endpoints, token uses the standard claim types (`NameIdentifier`, `Name`, `Email`, `Role`)
- **Email confirmation**: a confirmation link is emailed on registration (SMTP), and users must confirm before logging in
- **Audit tracking**: categories and products automatically record `CreatedAt`, `CreatedBy`, `UpdatedAt` and `UpdatedBy` when saved
- **Role seeding** at startup: `SuperAdmin`, `Admin`, `User`
- **Mapster** for mapping between entities and DTOs
- **EF Core migrations** with seed data for categories and brands

---

## Tech Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API (.NET 10) |
| ORM | Entity Framework Core 10 |
| Database | SQL Server |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Mapping | Mapster |
| API docs | OpenAPI (`Microsoft.AspNetCore.OpenApi`) |

---

## Project Structure

```
KASHOP/
├── KASHOP.PL/            # Presentation layer (Web API)
│   ├── Controllers/      # Auth, Brands, Categories, Products
│   ├── Utils/            # Startup seeders (roles)
│   ├── wwwroot/images/   # Uploaded images
│   └── Program.cs        # DI, Identity, JWT, localization setup
│
├── KASHOP.BLL/           # Business logic layer
│   ├── Common/           # Result<T> and ErrorType
│   ├── Settings/         # AuthService, Mapster config, supported languages
│   ├── CategoryService.cs
│   ├── ProductService.cs
│   ├── FileService.cs
│   └── TokenService.cs
│
└── KASHOP.DAL/           # Data access layer
    ├── Data/             # ApplicationDbContext
    ├── Models/           # Entities (Category, Product, Brand, translations, user)
    ├── DTO/              # Request and response models
    ├── Repositories/     # Generic repository
    └── Migrations/       # EF Core migrations
```

Dependencies flow one way: `PL → BLL → DAL`.

---

## Data Model

```
Category 1 ── * CategoryTranslation   (Name, Language)
Category 1 ── * Product
Product  1 ── * ProductTranslation    (Name, Description, Language)
Brand                                  (Name, Image)
ApplicationUser : IdentityUser         (FullName, City, Street)

Category, Product : AuditableEntity    (CreatedAt, CreatedBy, UpdatedAt, UpdatedBy)
```

Translatable fields live in separate translation tables, one row per language, instead of extra columns like `NameEn` / `NameAr`. This makes adding a new language a data change, not a schema change.

Audit fields are filled in one place: `ApplicationDbContext.SaveChangesAsync` reads the current user from the JWT and sets the values for every `AuditableEntity` being added or modified.

---

## API Endpoints

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| `POST` | `/api/Auth/Register` | Register a new user | |
| `POST` | `/api/Auth/Login` | Log in and get a JWT | |
| `GET` | `/api/Auth/confirm-email?userId=&token=` | Confirm an email (the link sent on registration) | |
| `GET` | `/api/Categories` | List categories | 🔒 |
| `GET` | `/api/Categories/{id}` | Get a category by id | 🔒 |
| `POST` | `/api/Categories` | Create a category with translations | 🔒 |
| `DELETE` | `/api/Categories/{id}` | Delete a category (only if it has no products) | 🔒 |
| `GET` | `/api/Brands` | List brands | |
| `POST` | `/api/Brands` | Add a brand | |
| `GET` | `/api/Products` | List products | 🔒 |
| `POST` | `/api/Products` | Create a product (multipart form, with image) | 🔒 |

🔒 = requires `Authorization: Bearer <token>`

Send `Accept-Language: ar` to get Arabic content, or `en` (default) for English.

### Example: create a category

```http
POST /api/Categories
Authorization: Bearer <token>
Content-Type: application/json

{
  "status": true,
  "translations": [
    { "name": "Electronics", "language": "en" },
    { "name": "إلكترونيات", "language": "ar" }
  ]
}
```

### Error handling

Every service method returns a `Result<T>`:

```csharp
public class Result<T>
{
    public T? Data { get; set; }
    public bool IsSuccess { get; }
    public List<string> Errors { get; set; }
    public ErrorType ErrorType { get; set; }   // Validation, UnAuthorized, Forbidden, NotFound, Conflict
}
```

Services create results with factory methods such as `Result<T>.Success(data)`, `Result<T>.NotFound([...])` or `Result<T>.Conflict([...])`, so the reason for a failure travels with it to the controller. Failed requests currently return `400 Bad Request` with the error messages.

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express or Developer edition)
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

### 1. Clone the repo

```bash
git clone https://github.com/HamzaAlshafe/KASHOP.git
cd KASHOP
```

### 2. Configure the database

Edit the connection string in `KASHOP.PL/appsettings.json` if your SQL Server instance isn't the default local one:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=.;Database=KASHOP;Integrated Security=True;Trust Server Certificate=True"
}
```

### 3. Set the JWT settings

The JWT values are not committed to the repo. Set them with [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets):

```bash
cd KASHOP.PL
dotnet user-secrets set "Jwt:SecretKey" "<a-long-random-key-at-least-32-characters>"
dotnet user-secrets set "Jwt:Issuer" "KASHOP"
dotnet user-secrets set "Jwt:Audience" "KASHOP"
```

### 4. Set the email (SMTP) settings

Registration sends a confirmation email. The host, port and sender address are in `appsettings.json` under `EmailSettings` (Gmail SMTP by default). Set your own sender address there, and keep the password in User Secrets:

```bash
dotnet user-secrets set "EmailSettings:Email" "<your-email@gmail.com>"
dotnet user-secrets set "EmailSettings:Password" "<your-app-password>"
```

For Gmail, use an [App Password](https://support.google.com/accounts/answer/185833), not your normal account password.

### 5. Apply migrations

```bash
dotnet ef database update --project KASHOP.DAL --startup-project KASHOP.PL
```

### 6. Run

```bash
dotnet run --project KASHOP.PL
```

In development, the OpenAPI document is available at `/openapi/v1.json`. You can also try the requests in `KASHOP.PL/KASHOP.PL.http` from Visual Studio or VS Code.

---

## What I'm Learning

- Splitting an API into presentation, business and data layers
- Generic repositories and the service layer pattern
- EF Core relationships, Fluent API configuration and migrations
- Storing multilingual data and request localization
- Handling file uploads in ASP.NET Core
- Authentication with Identity and JWT
- Async programming with `CancellationToken`
- Sending emails with SMTP and confirming accounts with Identity tokens
- Overriding `SaveChangesAsync` for automatic audit fields
- The Result pattern for returning errors without exceptions

---

## Author

**Hamza Alshafei**, Computer Systems Engineering student at the Arab American University (AAUP)

GitHub: [@HamzaAlshafe](https://github.com/HamzaAlshafe)
