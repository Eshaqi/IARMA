# 🛍️ PWMI – Product with Multiple Images API

[![.NET](https://img.shields.io/badge/.NET%209-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)
[![Database: SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/en-us/sql-server)

**IARMA** is a Web API built with **ASP.NET Core 9** following the **Clean Architecture principles**, implementing **CQRS with MediatR**, **AutoMapper**, and **Entity Framework Core**.  

This API provides a foundation for **user authentication**, **authorization**, and **role-based access control (RBAC)**.  
It is intended as an **educational project** and a **portfolio reference** — anyone can use it for learning purposes.

---

## 🚀 Features

- **User Authentication**
  - Register new users
  - Login with JWT authentication
  - Refresh token support (optional)

- **Role Management**
  - Create, update, delete roles
  - Assign roles to users
  - Role-based access control for endpoints

- **Clean Architecture**
  - Separation of concerns into layers:
    - **Domain** (Entities, core logic)
    - **Application** (CQRS, business rules, DTOs, validation)
    - **Infrastructure** (EF Core, Identity, persistence)
    - **API** (Controllers, middleware, DI)

- **CQRS with MediatR**
  - Command/Query separation
  - Handlers for requests
  - Decoupled business logic

- **AutoMapper**
  - Object-to-object mapping for DTOs and entities

- **Swagger / OpenAPI**
  - Interactive API documentation
  - Test endpoints directly from the browser

---

## 🛠️ Tech Stack

- **.NET 9 / ASP.NET Core Web API**
- **Entity Framework Core** (SQL Server by default)
- **ASP.NET Core Identity**
- **MediatR** (CQRS implementation)
- **AutoMapper**
- **FluentValidation**
- **Swagger / Swashbuckle**

---

## 🚀 Getting Started

1. Clone the Repository
2. Configure your SQL connection (appsettings.json) (note: if the appsettings.json is missing create your own appsettings.json file)
3. Run database migrations and update database
4. Run the API

📂 Project Structure:

src/
 ├── IARMA.Api             
 ├── IARMA.Application     
 ├── IARMA.Domain          
 ├── IARMA.Infrastructure  
 ├── IARMA.Persistence 
