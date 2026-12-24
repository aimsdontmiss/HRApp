# HRApp — Human Resources Management System

A .NET-based Human Resources Management System designed around **Domain-Driven Design (DDD)**, **Clean Architecture**, and a modular application structure.

HRApp aims to provide a foundation for managing employee information, employment lifecycles, and organizational HR processes through a maintainable, extensible backend.

## Overview

The project currently focuses on the **Employee** module, the foundational capability responsible for employee management.

The employee domain supports multiple compensation-based employee types, each with its own earnings calculation and business rules.

### Current Capabilities

- Support for multiple employee types:
  - Hourly employees
  - Salary employees
  - Commission employees
  - Salary-plus-commission employees
- Employee retrieval by ID.
- Employee listing.
- Employee filtering (in development).
- Employee DTO mapping.
- Domain value objects, including `EmployeeName` and `Money`.
- Repository abstraction through ports and adapters.
- Entity persistence using Entity Framework Core.

## Technology Stack

| Technology                | Purpose                          |
| ------------------------- | -------------------------------- |
| C# / .NET 10              | Application platform             |
| ASP.NET Core Minimal APIs | HTTP API                         |
| Entity Framework Core     | ORM and data persistence         |
| Microsoft SQL Server      | Relational database              |
| LINQ                      | Query composition                |
| Dependency Injection      | Application component management |

## Architecture

HRApp follows a layered architecture influenced by Clean Architecture and DDD.

```text
HRApp
└── Employee
|   ├── Domain
|   │   ├── Model/
|   │   │   ├── BaseEmployee.cs
|   │   │   ├── Employee Types...
|   │   │   └── ValueObjects/
|   │   ├── Port/
|   │   └── Factory/
|   │
|   ├── Application
|   │   ├── Api/
|   │   │   └── Dto/
|   │   └── Internals/
|   │       ├── Command/
|   │       ├── Query/
|   │       └── Interactor/
|   │
|   ├── Infrastructure
|   │   ├── Adapter/
|   │   └── Persistence/
|   │
|   └── Presentation
|       └── EmployeeRoutes.cs
|
└── Payroll
|     ├── Application/
|     ├── Domain/
|     ├── Infrastructure/
|     └── Presentation/
|
└── Program.cs
```

*Illustrative architectural layout; actual project directories may evolve.*

### Architectural Principles

**Domain-Driven Design**

Business rules and employee-specific behavior reside within the domain model. Employee types encapsulate their own earnings calculations and validation rules.

**Repository Pattern — Ports and Adapters**

The application defines repository contracts, while infrastructure provides their implementations. This keeps application logic independent of EF Core.

**Use Case Orchestration**

Application use cases coordinate business operations, including employee creation and retrieval.

**DTO Mapping**

Domain entities are mapped into employee-specific DTOs through a centralized mapper. API consumers receive data representations rather than direct access to domain entities.

## Employee Domain

EmployeeCore uses an inheritance-based employee model.

```text
BaseEmployee
├── HourlyEmployee
├── SalaryEmployee
├── CommissionEmployee
└── SalaryPlusCommissionEmployee
```

Each employee type implements its own earnings calculation.

The domain also incorporates value objects to represent concepts such as employee names and monetary values.

## API

The application exposes HTTP endpoints through ASP.NET Core Minimal APIs.

Current endpoint examples:

| Method | Endpoint           | Purpose                    |
| ------ | ------------------ | -------------------------- |
| GET    | `/employee`        | Retrieve employees         |
| GET    | `/employee/{id}`   | Retrieve an employee by ID |
| POST   | `/employee/add`    | Create an employee         |
| DELETE | `/employee/delete` | Delete an employee         |

*Endpoint contracts and request payloads are subject to change during development.*

## Getting Started

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server or SQL Server LocalDB
- Visual Studio 2022 or another compatible .NET IDE

### Running the Application

Clone the repository:

```bash
git clone <repository-url>
cd HRApp
```

Restore dependencies:

```bash
dotnet restore
```

Configure the database connection string in your application configuration.

Apply EF Core migrations:

```bash
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

The application will expose its HTTP endpoints according to the configured launch settings.

## Roadmap

The project is being developed incrementally, with EmployeeCore serving as the foundation.

- [ ] Employee update operations
- [ ] Employment status management
- [ ] Employee termination and reactivation workflows
- [ ] Employee contact information
- [ ] Employee history and audit logging
- [ ] Search pagination and sorting
- [ ] Authentication and role-based authorization
- [ ] Department and organizational management
- [ ] Attendance and leave management
- [ ] Compensation and payroll management

## Project Direction

The long-term objective is to evolve HRApp into a modular Human Resources Management System.

Future capabilities will be introduced as distinct business modules, allowing the application to grow without concentrating unrelated business responsibilities inside the Employee module.

The architectural emphasis is on maintainability, clear domain boundaries, testability, and practical application of modern .NET engineering principles.

---

**Status:** Active development
**Platform:** .NET 10
**Architecture:** DDD / Clean Architecture / Modular Monolith
