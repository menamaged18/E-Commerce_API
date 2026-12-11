# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["E-Commerce_API.slnx", "./"]
COPY ["E_Commerce.Domain/E_Commerce.Domain.csproj", "E_Commerce.Domain/"]
COPY ["E_Commerce.Application/E_Commerce.Application.csproj", "E_Commerce.Application/"]
COPY ["E_Commerce.Infrastructure/E_Commerce.Infrastructure.csproj", "E_Commerce.Infrastructure/"]
COPY ["E_Commerce.API/E_Commerce.API.csproj", "E_Commerce.API/"]

# Restore dependencies
RUN dotnet restore "E-Commerce_API.slnx"

# Copy the rest of the source code
COPY . .

# Build the API project
WORKDIR "/src/E_Commerce.API"
RUN dotnet build "E_Commerce.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "E_Commerce.API.csproj" -c Release -o /app/publish

# Final runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Install required runtime dependencies for SQL Server client (optional, for migrations at runtime)
# RUN apt-get update && apt-get install -y libicu72 && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "E_Commerce.API.dll"]