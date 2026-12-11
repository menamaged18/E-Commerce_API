# E-Commerce_API

## 🚀 Overview

E-Commerce API built with **ASP.NET Core 11** using **Onion Architecture**. Dependencies flow strictly inward:

**API → Infrastructure → Application → Domain**

The Domain layer has zero external dependencies.

## 🏗️ Architecture (4 Projects)

| Project | Type | Responsibility |
|---------|------|----------------|
| `E_Commerce.Domain` | Class Library | Entities, interfaces, enums — pure C#, no external deps |
| `E_Commerce.Application` | Class Library | DTOs, services, AutoMapper profiles |
| `E_Commerce.Infrastructure` | Class Library | EF Core DbContext, repositories, configurations, migrations |
| `E_Commerce.API` | ASP.NET Core Web API | Controllers, Program.cs, authentication, Swagger |

## 📋 Implementation Phases

### ✅ Phase 1: Solution Setup & Architecture Foundation
- Scaffolded .NET solution `E-Commerce_API.slnx`
- Created 4 projects with correct references
- Installed required NuGet packages

### ✅ Phase 2: Identity Module & Security
- `User` entity (inherits `IdentityUser` with FirstName, LastName, Address)
- ASP.NET Core Identity configured in Program.cs
- JWT TokenService for token generation
- `AuthenticationController` with login, register, email exists, current user, address endpoints

### ✅ Phase 3: Domain Layer (The Core)
- `BaseEntity` with `int Id`
- Product entities: `Product`, `ProductBrand`, `ProductType`
- Basket entities: `CustomerBasket`, `BasketItem`
- Order entities: `Order`, `OrderItem`, `OrderAddress`, `DeliveryMethod`, `ProductItemOrdered`, `OrderStatus` enum
- Interfaces: `IGenericRepository<T>`, `IUnitOfWork`

### ✅ Phase 4: Infrastructure Layer (Database & Configurations)
- `AppDbContext : IdentityDbContext<User>` with DbSets for all domain entities
- EF Core Fluent API configurations
- `GenericRepository<T>` and `UnitOfWork` implementations
- `InfrastructureServiceExtensions` for DI registration
- Initial SQL Server migration: `InitialCreate`

### ⏳ Phase 5: Application Layer & Product Module (Pending)
- Product DTOs and AutoMapper mapping profile
- Product services with navigation property handling
- `ProductsController` endpoints
## 📁 Project Structure

```
E-Commerce_API/
├── E-Commerce_API.slnx
├── ProjectOverviewAndInstrcutions.md
├── README.md
├── E_Commerce.API/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Controllers/
│   │   ├── AuthenticationController.cs
│   │   └── WeatherForecastController.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   └── E_Commerce.API.csproj
├── E_Commerce.Application/
│   ├── Identity/
│   │   ├── IAuthService.cs
│   │   ├── LoginDto.cs
│   │   ├── RegisterDto.cs
│   │   ├── UserDto.cs
│   │   └── AddressDto.cs
│   └── E_Commerce.Application.csproj
├── E_Commerce.Domain/
│   ├── Common/
│   │   └── BaseEntity.cs
│   ├── Identity/
│   │   ├── User.cs
│   │   └── Address.cs
│   ├── Interfaces/
│   │   ├── IGenericRepository.cs
│   │   └── IUnitOfWork.cs
│   ├── Products/
│   │   ├── Product.cs
│   │   ├── ProductBrand.cs
│   │   └── ProductType.cs
│   ├── Basket/
│   │   ├── CustomerBasket.cs
│   │   └── BasketItem.cs
│   └── Orders/
│       ├── Order.cs
│       ├── OrderItem.cs
│       ├── OrderAddress.cs
│       ├── DeliveryMethod.cs
│       ├── OrderStatus.cs
│       └── ProductItemOrdered.cs
├── E_Commerce.Infrastructure/
│   ├── Configurations/
│   │   ├── ProductConfiguration.cs
│   │   ├── DeliveryMethodConfiguration.cs
│   │   ├── OrderConfiguration.cs
│   │   └── OrderItemConfiguration.cs
│   ├── Identity/
│   │   └── AppDbContext.cs
│   ├── Repositories/
│   │   ├── GenericRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Migrations/
│   │   ├── 20261211201324_InitialCreate.cs
│   │   ├── 20261211201324_InitialCreate.Designer.cs
│   │   └── AppDbContextModelSnapshot.cs
│   ├── InfrastructureServiceExtensions.cs
│   └── E_Commerce.Infrastructure.csproj
```
## ⚙️ Setup & Run

### Prerequisites
- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (or update connection string in `appsettings.json`)

### Connection String

Update `E_Commerce.API/appsettings.json` if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Token": {
    "Key": "E-Commerce-API-Development-Secret-Key-With-At-Least-32-Characters",
    "Issuer": "E-Commerce-API",
    "Audience": "E-Commerce-Client"
  }
}
```

### Commands

```powershell
# Restore packages
dotnet restore

# Build the solution
dotnet build

# Apply migrations (creates the database)
dotnet ef database update --project E_Commerce.Infrastructure --startup-project E_Commerce.API

# Run the API
dotnet run --project E_Commerce.API
```

The API will be available at `https://localhost:5001` (or as configured in `launchSettings.json`).

### Swagger UI

Navigate to `/swagger` to explore and test the API endpoints. JWT Bearer authentication is configured for secured endpoints.
## 🔐 Authentication Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/authentication/login` | User login | No |
| POST | `/api/authentication/register` | User registration | No |
| GET | `/api/authentication/emailexists` | Check if email exists | No |
| GET | `/api/authentication/currentuser` | Get current user info | Yes |
| GET | `/api/authentication/address` | Get user address | Yes |
| PUT | `/api/authentication/address` | Update user address | Yes |

## 🛠️ Technologies

- ASP.NET Core 11
- Entity Framework Core 11 (SQL Server)
- ASP.NET Core Identity
- JWT Bearer Authentication
- Swashbuckle / Swagger
- AutoMapper

## 📌 Architecture Notes

- Dependencies flow inward only: API → Infrastructure → Application → Domain
- Domain layer has zero external dependencies
- Repository pattern with Unit of Work
- EF Core Fluent API configurations for all entity mappings
- Owned entities used for `OrderAddress` and `ProductItemOrdered`

---

*Current phase: Phase 4 complete. Awaiting confirmation to start Phase 5.*