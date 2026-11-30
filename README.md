# TechXpress

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity_Framework_Core-9.0.3-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![License](https://img.shields.io/badge/license-Not_Specified-lightgrey)

TechXpress is a full-featured e-commerce platform for technology and electronics products, built with ASP.NET Core MVC and Entity Framework Core.

## Features

### Storefront

- Browse products and categories
- Search and filter products
- Product details, specifications, ratings, and reviews
- Shopping cart and wishlist
- Checkout and Stripe payment integration
- Order tracking and order history
- User profile and account management
- ASP.NET Core Identity authentication

### Administration

- Sales and customer dashboard
- Product and category CRUD operations
- Inventory and price management
- Order processing and status updates
- Product image management
- Analytics and reporting

### AI and Integrations

- AI-powered commerce assistance
- SMTP email notifications
- Stripe payment processing
- DataTables, Bootstrap, jQuery, AJAX, and reporting tools

## Technology Stack

| Area | Technology |
| --- | --- |
| Backend | ASP.NET Core MVC, C#, .NET 8 |
| Data | Entity Framework Core 9, SQL Server |
| Authentication | ASP.NET Core Identity |
| Frontend | HTML, CSS, Bootstrap 5, JavaScript, jQuery |
| Payments | Stripe.NET |
| Tables | DataTables, X.PagedList |

## Architecture

```text
TechXpress/
├── TechXpress.Data/                 # Entities, DbContext, repositories, migrations
│   ├── Models/
│   ├── Repositories/
│   ├── UnitOfWork/
│   └── Migrations/
├── TechXpress.Services/             # Business and integration services
│   ├── CartItemsService/
│   ├── CategoriesService/
│   ├── CustomersService/
│   ├── OrdersService/
│   ├── Payment/
│   ├── ProductsService/
│   ├── ReviewsService/
│   └── ShoppingCartsService/
├── TechXpress.Web/                  # MVC web application
│   ├── Areas/Admin/                 # Administration area
│   ├── Controllers/
│   ├── Views/
│   ├── ViewModels/
│   ├── Services/
│   ├── Models/
│   ├── Middleware/
│   ├── Filters/
│   └── wwwroot/
└── TechXpress.sln
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or Visual Studio Code
- A Stripe account for payment testing
- An SMTP account for email notifications

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/TechXpressTeam/TechXpress.git
cd TechXpress
```

### 2. Configure SQL Server

The default development connection uses SQL Server LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TechXpressDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Update `TechXpress.Web/appsettings.json` or, preferably, use user secrets:

```bash
cd TechXpress.Web
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
```

### 3. Configure services

Set private values locally rather than committing credentials:

```bash
dotnet user-secrets set "AI:ApiKey" "YOUR_AI_API_KEY"
dotnet user-secrets set "Stripe:SecretKey" "YOUR_STRIPE_SECRET_KEY"
dotnet user-secrets set "Stripe:PublishableKey" "YOUR_STRIPE_PUBLISHABLE_KEY"
dotnet user-secrets set "EmailSettings:Username" "YOUR_SMTP_USERNAME"
dotnet user-secrets set "EmailSettings:FromAddress" "YOUR_FROM_ADDRESS"
dotnet user-secrets set "AdminSetup:Email" "YOUR_ADMIN_EMAIL"
```

The application loads `appsettings.json` and supports configuration overrides through .NET user secrets or environment variables.

### 4. Create the database

Install the EF Core CLI if needed:

```bash
dotnet tool install --global dotnet-ef
```

From the repository root, apply migrations:

```bash
dotnet ef database update --project TechXpress.Data --startup-project TechXpress.Web
```

### 5. Run the application

```bash
dotnet run --project TechXpress.Web
```

Open the HTTPS URL shown in the terminal. The default route opens the storefront, while the administration area is available through the configured Admin routes.

## Configuration

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server database connection |
| `AI:ApiKey` | AI commerce assistant API key |
| `Stripe:SecretKey` | Stripe server-side secret key |
| `Stripe:PublishableKey` | Stripe client-side publishable key |
| `EmailSettings:*` | SMTP email settings |
| `AdminSetup:Email` | Initial administrator account setup |

> Never commit real API keys, SMTP passwords, or Stripe secrets. Add environment-specific credentials with user secrets or environment variables.

## Development

Build the solution:

```bash
dotnet build TechXpress.sln
```

Run the web project:

```bash
dotnet run --project TechXpress.Web
```

Create a new migration:

```bash
dotnet ef migrations add MIGRATION_NAME --project TechXpress.Data --startup-project TechXpress.Web
```

Update the database:

```bash
dotnet ef database update --project TechXpress.Data --startup-project TechXpress.Web
```

## Security

- ASP.NET Core Identity with role-based authorization
- Password strength requirements
- Unique email validation
- HTTPS redirection
- Exception handling and HSTS outside development
- Stripe secret keys configured separately from source code

## Contributing

1. Fork the repository.
2. Create a feature branch:

   ```bash
   git checkout -b feature/your-feature
   ```

3. Commit and push your changes.
4. Open a pull request with a clear description and testing steps.

## Team

<div align="center">

### Development Team

| Team Member | Role |
|:--|:--|
| **Mohamed Ehab Sayed** | Full-Stack Developer |
| **Eslam Bahaa Gouda** | Full-Stack Developer |
| **Abdullah Saleh Mohamed** | Full-Stack Developer |
| **Mohamed Mahmoud Abdelrhman** | Full-Stack Developer |

### Supervision

| Trainer | Organization |
|:--|:--|
| **Eng. Ayed Ali** | **YAT Learning Centers** |

</div>

## License

No license has been specified for this repository. All rights are reserved by the project owners unless a license is added.
