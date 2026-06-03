# BookLibrary - EF Core Console App

> A learning project demonstrating Entity Framework Core fundamentals with a Book Library Management System

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/EF%20Core-8.x-512BD4)](https://learn.microsoft.com/en-us/ef/core/)

## About

Console application implementing the **Code-First** Entity Framework Core approach with:

* Entity modeling using navigation properties
* Fluent API configurations
* One-to-Many relationships
* Database migrations

---

## Database Schema

```text
Authors (1) ──── (N) Books (N) ──── (1) Categories
```

### Entities

* Authors
* Books
* Categories

### Features

* ISBN uniqueness
* Foreign key constraints
* Delete restrictions

---

## Quick Start

### Prerequisites

* .NET SDK 8.0 or later
* SQL Server 2019 or later

### Setup

```bash
# Clone repository
git clone https://github.com/yourusername/BookLibrary.git
cd BookLibrary

# Install EF Core tools
dotnet tool install --global dotnet-ef

# Restore packages
dotnet restore

# Update connection string in Data/BookLibraryDbContextFactory.cs
# Server=YOUR_SERVER;Database=BookLibraryDB;Trusted_Connection=True;TrustServerCertificate=True

# Create migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update

# Run application
dotnet run
```

---

## Project Structure

```text
BookLibrary/
├── Entities/
│   ├── Author.cs
│   ├── Book.cs
│   └── Category.cs
├── Data/
│   ├── Configurations/
│   ├── BookLibraryDbContext.cs
│   └── BookLibraryDbContextFactory.cs
├── Migrations/
├── Program.cs
└── BookLibrary.csproj
```

---

## Connection Strings

### Windows Authentication

```text
Server=YOUR_SERVER;Database=BookLibraryDB;Trusted_Connection=True;TrustServerCertificate=True
```

### SQL Server Authentication

```text
Server=YOUR_SERVER;Database=BookLibraryDB;User Id=USER;Password=PASS;TrustServerCertificate=True
```

### LocalDB

```text
Server=(localdb)\mssqllocaldb;Database=BookLibraryDB;Trusted_Connection=True
```

---

## Common EF Core Commands

```bash
# Create a new migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# View migration history
dotnet ef migrations list

# Remove database
dotnet ef database drop
```

---

## Learning Outcomes

* Code-First database design
* Entity relationships (1:N)
* Fluent API configuration
* Migration workflows
* Design-time DbContext factory

---

## Future Improvements

* [ ] Migrate to ASP.NET Core MVC
* [ ] Implement Repository Pattern
* [ ] Add CRUD operations
* [ ] Build REST API
* [ ] Add Validation Rules
* [ ] Seed Initial Data
* [ ] Implement Unit Testing

---

## Resources

* [EF Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
* [Code-First Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
* [Fluent API Configuration](https://learn.microsoft.com/en-us/ef/core/modeling/)

---

## License

This project is intended for educational and learning purposes.

Feel free to use, modify, and extend it for your own learning journey.

---

<p align="center">
  Star the repository if you found it useful.
</p>
