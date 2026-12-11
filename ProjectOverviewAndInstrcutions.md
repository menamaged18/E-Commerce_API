🚀 Project Plan: E-Commerce API (Onion Architecture)
This document outlines a phased implementation plan for building the E-Commerce API using .NET.
Architecture: Onion Architecture with 4 projects: Domain, Application, Infrastructure, and API.
Dependency Rule: Dependencies must only flow inward (API → Infrastructure → Application → Domain). The Domain layer must have zero external dependencies.

📌 Phase 1: Solution Setup & Architecture Foundation
Goal: Scaffold the solution, establish the 4 projects, set up dependencies, and configure reference rules.
Tasks:
Create a new .NET Solution named E_Commerce.sln.
Create 4 Class Library / Web API projects:
E_Commerce.Domain (Class Library)
E_Commerce.Application (Class Library)
E_Commerce.Infrastructure (Class Library)
E_Commerce.API (ASP.NET Core Web API)
Add Project References strictly following this rule:
Application references Domain.
Infrastructure references Domain and Application.
API references Application and Infrastructure.
Domain references nothing.
Install necessary NuGet packages:
API: Microsoft.AspNetCore.Authentication.JwtBearer, Swashbuckle.AspNetCore
Infrastructure: Microsoft.EntityFrameworkCore.SqlServer, Microsoft.EntityFrameworkCore.Tools, StackExchange.Redis, Microsoft.AspNetCore.Identity.EntityFrameworkCore, Stripe.net
Application: AutoMapper.Extensions.Microsoft.DependencyInjection

📌 Phase 2: Identity Module & Security
Goal: Implement user management, JWT authentication, and address management.
Tasks:
User Entity: Create User entity in Domain (inheriting from IdentityUser). Add FirstName, LastName, and an Address property.
Identity Setup: Configure ASP.NET Core Identity in Program.cs.
Token Service: Create a TokenService to generate JWT tokens (handling claims and roles).
Auth Services: Create IAuthService and AuthService (Login, Register, GetCurrentUser, UpdateAddress).
Controller: Create AuthenticationController with endpoints:
POST /api/authentication/login
POST /api/authentication/register
GET /api/authentication/emailexists
GET /api/authentication/currentuser (Add [Authorize])
GET /api/authentication/address (Add [Authorize])
PUT /api/authentication/address (Add [Authorize])

📌 Phase 3: Domain Layer (The Core)
Goal: Define pure C# entities and interfaces with no EF Core or external dependencies.
Tasks:
Create Base Entity: BaseEntity with an int Id property.
Product Entities:
Product (Id, Name, Description, PictureUrl, decimal Price, int BrandId, int TypeId, and navigation properties).
ProductBrand (Id, Name).
ProductType (Id, Name).
Basket Entities:
CustomerBasket (string Id, ICollection<BasketItem> Items).
BasketItem (int Id, string Name, string PictureUrl, decimal Price, int Quantity).
Order Entities:
Order (UserEmail, DateTimeOffset OrderDate, OrderStatus Status, OrderAddress ShippingAddress, DeliveryMethod DeliveryMethod, ICollection<OrderItem> Items, decimal SubTotal, decimal Total).
OrderItem (Id, ProductItemOrdered, ProductId, ProductName, PictureUrl, Price, Quantity).
OrderAddress (FirstName, LastName, Street, City, Country).
DeliveryMethod (Id, ShortName, Description, DeliveryTime, Price).
OrderStatus (Enum: Pending, PaymentReceived, PaymentFailed).
Interfaces (Contracts):
IGenericRepository<T> (GetByIdAsync, GetAllAsync, Add, Update, Delete).
IUnitOfWork (SaveChangesAsync).

📌 Phase 4: Infrastructure Layer (Database & Configurations)
Goal: Implement EF Core, configurations, and repository patterns.
Tasks:
DbContext: Create AppDbContext inheriting from IdentityDbContext<User> (setup User entity later, just use default for now).
Entity Configurations (Fluent API):
Product: Name nvarchar(100), Description nvarchar(500), PictureUrl nvarchar(200), Price decimal(18,2).
DeliveryMethod: Price decimal(8,2), ShortName max 50, Description max 100, DeliveryTime max 50.
Order: SubTotal decimal(8,2), OrderAddress configured as an Owned Entity (Max length 50 for all address fields).
OrderItem: Price decimal(8,2).
Implement Repositories:
GenericRepository<T> implementing IGenericRepository<T>.
UnitOfWork implementing IUnitOfWork.
Dependency Injection: Create an InfrastructureServiceExtensions class to register DbContext, Repositories, and UnitOfWork.
Migrations: Generate the initial migration for SQL Server.

📌 Phase 5: Application Layer & Product Module (Vertical Slice)
Goal: Implement services, DTOs, and the first set of endpoints (Product module).
Tasks:
DTOs: Create ProductDto, BrandDto, and TypeDto.
AutoMapper: Create a MappingProfile to map Entities to DTOs.
Product Services:
Create IProductService and ProductService with methods: GetAllProductsAsync(), GetProductByIdAsync(int id), GetAllBrandsAsync(), GetAllTypesAsync().
Note: Address the GetAllAsync() navigation property issue (Brand/Type) by using .Include() inside the service for now. (Specification pattern will come later).
API Setup:
Register Application services in Program.cs.
Create ProductsController with endpoints:
GET /api/products
GET /api/products/{id}
GET /api/products/brands
GET /api/products/types

📌 Phase 6: Basket Module (Redis)
Goal: Implement temporary data storage using Redis.
Tasks:
Repository: Create IBasketRepository in Application, and BasketRepository in Infrastructure (using StackExchange.Redis). Methods: GetBasketAsync, UpdateBasketAsync, DeleteBasketAsync.
Services: Create IBasketService and BasketService. Handle the creation/update logic.
API Setup: Register Redis connection in Program.cs.
Controller: Create BasketsController with endpoints:
GET /api/baskets?id={id}
POST /api/baskets
DELETE /api/baskets/{id}

📌 Phase 7: Order & Payment Modules
Goal: Implement basket-to-order conversion, Stripe integration, and order tracking.
Tasks:
Order Services:
IOrderService and OrderService.
Implement CreateOrderAsync: Fetch basket from Redis, validate product prices against the DB, map basket items to OrderItems, calculate SubTotal and Total (+ DeliveryMethod cost), save to DB.
Implement GetOrdersForUserAsync, GetOrderByIdAsync, and GetDeliveryMethodsAsync.
Order Controller: Create OrdersController with the specified endpoints (POST /api/orders, GET /api/orders, GET /api/orders/{id}, GET /api/orders/deliveryMethods).
Payment (Stripe):
Create IPaymentService and PaymentService.
Implement CreateOrUpdatePaymentIntent(string basketId) returning a Stripe PaymentIntent.
Create PaymentsController with POST /api/payments/{basketId}.

📌 Phase 8: Caching, Seeding & Final Polish
Goal: Add response caching, seed default data, and ensure everything runs smoothly.
Tasks:
Caching: Configure Redis Output Caching in Program.cs for [HttpGet] endpoints. Configure Configurable TTL.
Data Seeding:
Create a DbSeeder in Infrastructure.
Seed Default Roles: "Admin", "SuperAdmin".
Seed Delivery Methods.
Seed Brands, Types, and basic Products for testing.
Middleware: Add a global exception handling middleware to return consistent API error responses (ProblemDetails).
Documentation: Ensure Swagger is fully configured with JWT Bearer auth support so the user can test endpoints easily.
Run & Test: Ensure dotnet build and dotnet run succeed without errors.

🛑 Agent Execution Instructions:
Do not attempt to write the entire solution in one go.
Execute Phase by Phase.
After completing a Phase, run dotnet build to verify the code compiles successfully before moving to the next phase.
Await my approval to proceed to the next phase.


