# Azure Marketplace SaaS Landing Page

A clean, reusable landing page template for Azure Marketplace SaaS applications. Built with ASP.NET Core 9.0.

## Features

- **Marketplace Integration** - Token resolution, subscription activation, webhook handling
- **Admin Dashboard** - View subscription stats and recent activity
- **Subscription Management** - Filter, search, and manage all subscriptions
- **Configurable Branding** - Customize colors, logo, text via configuration
- **Professional UI** - Modern, responsive design
- **Minimal Dependencies** - No Identity overhead, focused codebase

## Screenshots

### Landing Page (Customer-facing)
Customers are redirected here after purchasing from Azure Marketplace.

### Dashboard (Admin)
View subscription statistics and recent activity.

### Subscriptions Page (Admin)
Filter and manage all subscriptions.

## Quick Start

### 1. Clone the repository

```bash
git clone https://github.com/yourusername/azure-marketplace-landing-page.git
cd azure-marketplace-landing-page
```

### 2. Configure User Secrets

```bash
dotnet user-secrets init
dotnet user-secrets set "AzureAd:TenantId" "your-tenant-id"
dotnet user-secrets set "AzureAd:BackendApp:ClientId" "your-client-id"
dotnet user-secrets set "AzureAd:BackendApp:ClientSecret" "your-client-secret"
```

### 3. Update Branding

Edit `appsettings.json`:

```json
"Branding": {
  "AppName": "Your SaaS App",
  "CompanyName": "Your Company",
  "SupportEmail": "support@yourcompany.com",
  "PrimaryColor": "#0078d4",
  "LogoUrl": "/images/logo.png",
  "SuccessRedirectUrl": "https://yourcompany.com/get-started",
  "SuccessButtonText": "Get Started",
  "SuccessMessage": "Your subscription is now active!"
}
```

### 4. Run the application

```bash
dotnet ef database update
dotnet run
```

## Azure Marketplace Configuration

In [Partner Center](https://partner.microsoft.com/dashboard/commercial-marketplace), configure:

| Setting | Value |
|---------|-------|
| Landing page URL | `https://yourdomain.com/landing` |
| Connection webhook | `https://yourdomain.com/api/webhook` |
| Azure AD Tenant ID | Your tenant ID |
| Azure AD Application ID | Your BackendApp client ID |

## Project Structure

```
├── Pages/
│   ├── Landing.cshtml        # Marketplace activation (customer-facing)
│   ├── Index.cshtml          # Admin dashboard
│   ├── Subscriptions.cshtml  # Subscription management
│   └── Api/
│       └── Webhook.cshtml    # Marketplace webhook handler
├── Services/
│   └── MarketplaceService.cs # Azure Marketplace API client
├── Models/
│   ├── Subscription.cs       # Subscription entity
│   └── BrandingOptions.cs    # Branding configuration
├── Data/
│   └── ApplicationDbContext.cs
└── appsettings.json          # Configuration
```

## Endpoints

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/` | GET | Admin dashboard |
| `/subscriptions` | GET | Subscription management |
| `/landing?token=xxx` | GET | Marketplace activation |
| `/api/webhook` | POST | Marketplace events |

## Webhook Events Handled

- `Unsubscribe` - Subscription cancelled
- `Suspend` - Subscription suspended (payment issue)
- `Reinstate` - Subscription reactivated
- `ChangePlan` - Plan changed
- `ChangeQuantity` - Quantity changed

## Requirements

- .NET 9.0 SDK
- SQL Server (LocalDB for development)
- Azure AD App Registration

## Deployment

### Azure App Service

1. Create an Azure SQL Database
2. Update connection string in Azure App Service configuration
3. Add User Secrets as Application Settings
4. Deploy via Visual Studio, GitHub Actions, or Azure CLI

### Environment Variables for Production

```
ConnectionStrings__DefaultConnection=your-azure-sql-connection
AzureAd__TenantId=your-tenant-id
AzureAd__BackendApp__ClientId=your-client-id
AzureAd__BackendApp__ClientSecret=your-client-secret
```

## License

MIT License - feel free to use for your Azure Marketplace SaaS applications.

## Contributing

Contributions welcome! Please open an issue or submit a pull request.
