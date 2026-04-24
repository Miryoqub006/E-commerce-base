# E-Commerce API with Stripe Integration

Professional .NET 8/10 Backend service for an e-commerce platform, featuring a robust cart system and secure payment processing.

## 🚀 Technologies
- **Framework:** .NET 8/10 Web API
- **Architecture:** Onion (Clean) Architecture
- **Database:** SQL Server (EF Core)
- **Patterns:** Repository Pattern, Dependency Injection, DTO
- **Payments:** Stripe API
- **Mapping:** AutoMapper

## 🛠 Key Features
- **Cart Management:** Persistent shopping cart with cross-device synchronization.
- **Secure Checkout:** Full integration with Stripe Checkout for global payments.
- **Product & Category Management:** Hierarchical data structure with Guid-based identification.
- **Validation:** Strict data validation using Data Annotations and modern C# `required` keywords.
- **Archive System:** Post-checkout historical data preservation for orders.

## 📂 Architecture Overview
The project is built on **Onion Architecture** to ensure high maintainability and testability:
- **Domain:** Pure entities and repository interfaces.
- **Application:** Business logic, services, and DTOs.
- **Infrastructure:** Database context and repository implementations.
- **API:** Controllers and configuration.

## ⚙️ Configuration
Add your Stripe keys and Database connection string to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=MyEcommerce;..."
  },
  "Stripe": {
    "SecretKey": "sk_test_...",
    "PublishableKey": "pk_test_..."
  }
}
