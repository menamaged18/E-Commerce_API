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

### ✅ Phase 5: Application Layer & Product Module
- Product DTOs: `ProductDto`, `BrandDto`, `TypeDto`
- AutoMapper `ProductMappingProfile` with entity-to-DTO mapping
- `IProductService` and `ProductService` with `GetAllProductsAsync()`, `GetProductByIdAsync(int id)`, `GetAllBrandsAsync()`, `GetAllTypesAsync()`
- Navigation properties (`Brand`, `Type`) loaded via `.Include()` in the service
- `ProductsController` with endpoints: `GET /api/products`, `GET /api/products/{id}`, `GET /api/products/brands`, `GET /api/products/types`
- `ApplicationServiceExtensions` for DI registration

### ✅ Phase 6: Basket Module (Redis)
- `IBasketRepository` in Application with `GetBasketAsync`, `UpdateBasketAsync`, `DeleteBasketAsync`
- `BasketRepository` in Infrastructure using StackExchange.Redis (JSON serialization, 30-day expiry)
- `IBasketService` and `BasketService` in Application for business logic
- Redis connection registered in `InfrastructureServiceExtensions` (singleton)
- `BasketsController` with endpoints: `GET /api/baskets?id={id}`, `POST /api/baskets`, `DELETE /api/baskets/{id}`
- Redis connection string added to `appsettings.json`

### ✅ Phase 7: Order & Payment Modules
- `OrderDto`, `OrderItemDto`, `DeliveryMethodDto`, `OrderAddressDto`, `CreateOrderDto` DTOs
- AutoMapper mapping for Order entities → DTOs
- `IOrderService` and `OrderService`:
  - `CreateOrderAsync`: Fetches basket from Redis, validates product prices against DB, maps basket items to OrderItems, calculates SubTotal + Total (with DeliveryMethod cost), saves to DB
  - `GetOrdersForUserAsync`: Gets orders filtered by buyer email
  - `GetOrderByIdAsync`: Gets order by ID
  - `GetDeliveryMethodsAsync`: Gets all delivery methods
- `IPaymentService` and `PaymentService` (Infrastructure, Stripe.net):
  - `CreateOrUpdatePaymentIntent(string basketId)`: Creates Stripe PaymentIntent, returns client secret
- `OrdersController` with endpoints: `POST /api/orders`, `GET /api/orders`, `GET /api/orders/{id}`, `GET /api/orders/deliveryMethods` (all `[Authorize]`)
- `PaymentsController` with endpoint: `POST /api/payments/{basketId}` (`[Authorize]`)
- Stripe secret key added to `appsettings.json`

### ✅ Phase 8: Caching, Seeding & Final Polish
- **Redis Output Caching**: Configured in `Program.cs` for `[HttpGet]` endpoints with configurable TTL
- **Database Seeding (`DbSeeder`)**:
  - Automatically seeds default Identity roles (`Admin`, `SuperAdmin`)
  - Seeds default `DeliveryMethod` options
  - Seeds sample `ProductBrand`, `ProductType`, and `Product` catalog data on startup
- **Global Exception Handling Middleware**: Catches unhandled exceptions and returns standardized `ProblemDetails` JSON responses
- **Swagger Documentation**: Fully configured with JWT Bearer authentication support for testing secured endpoints in Swagger UI
- Verified clean build and runtime execution (`dotnet build` & `dotnet run`)

## 📁 Project Structure

```
E-Commerce_API/
├── E-Commerce_API.slnx
├── ProjectOverviewAndInstrcutions.md
├── README.md
├── Dockerfile
├── docker-compose.yml
├── .dockerignore
├── E_Commerce.API/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Middleware/
│   │   └── ExceptionMiddleware.cs
│   ├── Controllers/
│   │   ├── AuthenticationController.cs
│   │   ├── BasketsController.cs
│   │   ├── OrdersController.cs
│   │   ├── PaymentsController.cs
│   │   └── ProductsController.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   └── E_Commerce.API.csproj
├── E_Commerce.Application/
│   ├── ApplicationServiceExtensions.cs
│   ├── Basket/
│   │   ├── BasketService.cs
│   │   ├── BasketServiceExtensions.cs
│   │   ├── IBasketRepository.cs
│   │   └── IBasketService.cs
│   ├── DTOs/
│   │   ├── BrandDto.cs
│   │   ├── CreateOrderDto.cs
│   │   ├── DeliveryMethodDto.cs
│   │   ├── OrderAddressDto.cs
│   │   ├── OrderDto.cs
│   │   ├── OrderItemDto.cs
│   │   ├── ProductDto.cs
│   │   └── TypeDto.cs
│   ├── Identity/
│   │   ├── IAuthService.cs
│   │   ├── LoginDto.cs
│   │   ├── RegisterDto.cs
│   │   ├── UserDto.cs
│   │   └── AddressDto.cs
│   ├── MappingProfiles/
│   │   └── ProductMappingProfile.cs
│   ├── Orders/
│   │   ├── IOrderService.cs
│   │   └── OrderService.cs
│   ├── Payments/
│   │   └── IPaymentService.cs
│   ├── Products/
│   │   ├── IProductService.cs
│   │   └── ProductService.cs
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
│   ├── Data/
│   │   └── DbSeeder.cs
│   ├── Identity/
│   │   └── AppDbContext.cs
│   ├── Repositories/
│   │   ├── BasketRepository.cs
│   │   ├── GenericRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Payments/
│   │   └── PaymentService.cs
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
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True",
    "Redis": "localhost:6379"
  },
  "Token": {
    "Key": "E-Commerce-API-Development-Secret-Key-With-At-Least-32-Characters",
    "Issuer": "E-Commerce-API",
    "Audience": "E-Commerce-Client"
  },
  "Stripe": {
    "SecretKey": "sk_test_your_stripe_secret_key_here"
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

## 🐳 Docker

### Prerequisites
- [Docker](https://www.docker.com/products/docker-desktop/)
- [Docker Compose](https://docs.docker.com/compose/)

### Run with Docker Compose (API + MSSQL Server)

From the solution root:

```powershell
# Build and start both the API and SQL Server containers
docker-compose up --build

# Run in detached mode
docker-compose up --build -d

# Stop and remove containers
docker-compose down

# Remove containers and the database volume (warning: deletes all data)
docker-compose down -v
```

### Service Details

| Service | Container | Port | Description |
|---------|-----------|------|-------------|
| `ecommerce-db` | MSSQL Server 2022 Express | 1433 | SQL Server database |
| `ecommerce-api` | E-Commerce API | 8080 | ASP.NET Core Web API |

### Environment Variables

The `docker-compose.yml` configures the following:

- `ConnectionStrings__DefaultConnection` — SQL Server connection string pointing to the `ecommerce-db` container
- `Token__Key`, `Token__Issuer`, `Token__Audience` — JWT token settings
- `ASPNETCORE_ENVIRONMENT` — Set to `Development`
- `ASPNETCORE_URLS` — API listens on `http://+:8080`

### Apply Migrations in Docker

Once containers are running, apply the initial migration to create the database schema:

```powershell
# Execute inside the API container
docker exec -it ecommerce-api dotnet ef database update
```

Or run migrations locally before building:

```powershell
dotnet ef database update --project E_Commerce.Infrastructure --startup-project E_Commerce.API
```

## 🔐 Authentication Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/authentication/login` | User login | No |
| POST | `/api/authentication/register` | User registration | No |
| GET | `/api/authentication/emailexists` | Check if email exists | No |
| GET | `/api/authentication/currentuser` | Get current user info | Yes |
| GET | `/api/authentication/address` | Get user address | Yes |
| PUT | `/api/authentication/address` | Update user address | Yes |

## 🛍️ Product Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/products` | Get all products (includes Brand & Type) | No |
| GET | `/api/products/{id}` | Get product by ID | No |
| GET | `/api/products/brands` | Get all product brands | No |
| GET | `/api/products/types` | Get all product types | No |

## 🛒 Basket Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/baskets?id={id}` | Get basket by ID | No |
| POST | `/api/baskets` | Create or update basket | No |
| DELETE | `/api/baskets/{id}` | Delete basket by ID | No |

## 📦 Order Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/orders` | Create order from basket | Yes |
| GET | `/api/orders` | Get orders for current user | Yes |
| GET | `/api/orders/{id}` | Get order by ID | Yes |
| GET | `/api/orders/deliveryMethods` | Get all delivery methods | Yes |

## 💳 Payment Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/payments/{basketId}` | Create or update Stripe PaymentIntent | Yes |

## 🛠️ Technologies

- ASP.NET Core 11
- Entity Framework Core 11 (SQL Server)
- ASP.NET Core Identity
- JWT Bearer Authentication
- Swashbuckle / Swagger
- AutoMapper
- StackExchange.Redis
- Stripe.net

## 📌 Architecture Notes

- Dependencies flow inward only: API → Infrastructure → Application → Domain
- Domain layer has zero external dependencies
- Repository pattern with Unit of Work
- EF Core Fluent API configurations for all entity mappings
- Owned entities used for `OrderAddress` and `ProductItemOrdered`

---
