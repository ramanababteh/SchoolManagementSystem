# School Management System API

A backend School Management System built with **ASP.NET Core Web API (.NET 10)**, **Entity Framework Core**, and **Microsoft SQL Server**.

The system provides APIs for managing academic operations, including students, guardians, employees, academic years, semesters, classes, subjects, enrollments, attendance, assessments, grades, installments, and payments.

It follows a layered architecture with separation of concerns, service and repository patterns, DTO-based data transfer, centralized exception handling, and JWT-based authentication with role-based authorization.

---

## Table of Contents

- [Features](#features)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Database Setup and Seeding](#database-setup-and-seeding)
- [Authentication and Authorization](#authentication-and-authorization)
- [API Endpoints](#api-endpoints)
- [API Documentation](#api-documentation)
- [Validation and Error Handling](#validation-and-error-handling)

---

## Features

### Academic Management
- Manage academic years and semesters.
- Manage sections and subjects.
- Assign teachers and subjects to sections and semesters.
- Track academic period statuses.

### Student Management
- Manage students and their guardians.
- Manage student enrollments in academic sections.
- Support different student and enrollment statuses.
- Track enrollment history.

### Academic Operations
- Record and manage student attendance.
- Create assessments with configurable types and maximum scores.
- Assign assessment weights.
- Record and update student grades.
- Calculate final student results.
- Approve final results.

### Employee and User Management
- Manage school employees and their positions.
- Create and manage system user accounts.
- Support role-based access control.
- Activate and deactivate employees and users.
- Change account passwords.

### Financial Management
- Manage student installment plans.
- Track installment payment statuses.
- Record payments using different payment methods.
- Track outstanding installment balances.

### Security and Application Infrastructure
- JWT access-token authentication.
- Role-based authorization.
- Secure password hashing.
- Centralized exception handling middleware.
- HTTP request logging middleware.
- DTO validation and structured validation responses.

---

## Architecture

The solution is organized into four projects:

| Project | Responsibility |
|---|---|
| **API** | Application entry point, controllers, HTTP pipeline, authentication configuration, and middleware. |
| **Core** | Domain models, enums, DTOs, common types, and repository/service interfaces. |
| **DataAccess** | Entity Framework Core DbContext, entity configurations, repositories, Unit of Work, migrations, and database seeding. |
| **Infrastructure** | Application services, business logic, mapping extensions, JWT implementation, and dependency-injection registrations. |

### Architectural Patterns

The application uses:

- **Layered Architecture** to separate application responsibilities.
- **Repository Pattern** to abstract data access.
- **Unit of Work Pattern** to coordinate repository operations and persistence.
- **Dependency Injection** to manage application dependencies.
- **DTOs** to separate API contracts from domain entities.
- **Service Layer** to encapsulate business rules and validation.
- **Entity Configurations** to define database mappings and relationships independently of domain models.

### Project Dependencies

The project references follow this direction:

- `DataAccess` → `Core`
- `Infrastructure` → `Core`, `DataAccess`
- `API` → `Core`, `Infrastructure`

---

## Technology Stack

| Technology | Usage |
|---|---|
| C# | Main programming language |
| .NET 10 | Application framework |
| ASP.NET Core Web API | RESTful API development |
| Entity Framework Core 10 | ORM and database access |
| Microsoft SQL Server | Relational database |
| JWT Bearer Authentication | Authentication |
| ASP.NET Core Identity Password Hasher | Password hashing |
| Built-in OpenAPI | API specification |

---

## Getting Started

### Prerequisites

Make sure the following are installed:

- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Express (if using the default connection string)
- Visual Studio 2022 or another .NET-compatible IDE
- Postman (recommended for API testing)

### 1. Clone the Repository

```bash
git clone <https://github.com/ramanababteh/SchoolManagementSystem.git>
cd SchoolManagementSystem
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Configure the Database

The default Development connection string is configured for SQL Server Express.

Update `API/appsettings.Development.json` if your SQL Server instance or database name is different.

### 4. Configure JWT Settings

The application requires a secure JWT secret key.

For local development, configure it using .NET User Secrets:

```bash
dotnet user-secrets set "Jwt:SecretKey" "<YOUR_BASE64_SECRET_KEY>" --project API
```

The secret must be Base64-encoded and decode to at least 64 bytes.

Do not commit real secret keys or credentials to source control.

### 5. Run the Application

From the solution directory:

```bash
dotnet build
dotnet run --project API
```

The application will start using the configured ASP.NET Core launch settings.

---

## Database Setup and Seeding

The application uses **Entity Framework Core Code-First** with SQL Server.

Database schema changes are managed through EF Core migrations.

When the application runs in the **Development** environment, the database initializer automatically:

1. Applies pending database migrations.
2. Inserts the required development and testing data.
3. Checks for existing records to avoid inserting duplicate seed data on subsequent application starts.

The seed data covers all major application areas, including:

- Employees and system users.
- Academic years and semesters.
- Sections, subjects, and teacher assignments.
- Guardians, students, and enrollments.
- Assessments, grades, and attendance records.
- Installments and payments.

The initializer is designed to be repeatable. It does not delete existing records or reset the database.

### Development Test Accounts

The following accounts are created by the development seed:

| Role | Username |
|---|---|
| Admin | `admin` |
| Teacher | `teacher.math` |
| Teacher | `teacher.english` |
| Accountant | `accountant` |

**Default password for all seeded accounts:**

```text
School@2026#Test
```

These credentials are intended for local development and testing only.

Passwords are stored as hashes using ASP.NET Core Identity's `IPasswordHasher<User>`.

> **Note:** Automatic migration and seeding are enabled only in the Development environment. Production database migrations and initial data provisioning should be handled through an explicit deployment process.

---

## Authentication and Authorization

The API uses **JWT Bearer Authentication** to protect secured endpoints.

To authenticate:

1. Send a `POST` request to:

   ```http
   POST /api/Auth/login
   ```

2. Provide a valid username and password.

3. Retrieve the access token from the response.

4. Include the token in the `Authorization` header when accessing protected endpoints:

   ```http
   Authorization: Bearer <ACCESS_TOKEN>
   ```

### Application Roles

The system supports three roles:

| Role | General Responsibility |
|---|---|
| `Admin` | Academic structure, employees, users, students, guardians, and enrollment management. |
| `Teacher` | Assessments, grades, and attendance operations. |
| `Accountant` | Installments and payment management. |

Access to individual endpoints is controlled through role-based authorization attributes.

---

## API Endpoints

All endpoints use the `/api` prefix.

### Authentication

| Method | Endpoint | Access |
|---|---|---|
| POST | `/api/Auth/login` | Public |

### Academic Management

| Resource | Available Operations | Access |
|---|---|---|
| Academic Years | Create, retrieve, list, delete | Admin |
| Semesters | Create, retrieve, list, update status, delete | Admin |
| Sections | Create, retrieve, list, update, delete | Admin |
| Subjects | Create, retrieve, list, delete | Admin |
| Class Subjects | Create, retrieve, list, update, delete | Admin |

### Employee and User Management

| Resource | Available Operations | Access |
|---|---|---|
| Employees | Create, retrieve, list, update, activate, deactivate, delete | Admin |
| Users | Create, retrieve, list, update, activate, deactivate | Admin |
| Change Password | Change current user's password | Authenticated User |

### Student Management

| Resource | Available Operations | Access |
|---|---|---|
| Guardians | Create, retrieve, list, update, delete | Admin |
| Students | Create, retrieve, list, update, update status, delete | Admin |
| Enrollments | Create, retrieve, list, calculate final result, approve final result, delete | Admin |

### Academic Operations

| Resource | Available Operations | Access |
|---|---|---|
| Assessments | Create, retrieve, list, update, delete | Teacher / Admin where authorized |
| Grades | Create, retrieve, list, update | Teacher / Admin where authorized |
| Attendance | Create, retrieve, list | Teacher / Admin where authorized |

### Financial Management

| Resource | Available Operations | Access |
|---|---|---|
| Installments | Create, retrieve, list, delete | Accountant |
| Payments | Create, retrieve, list | Accountant |

For exact HTTP methods, route parameters, and request/response DTOs, refer to the corresponding controllers and DTO definitions in the solution.

---

## API Documentation

The API documentation is available through Swagger UI when the application is running in the Development environment.

- **Swagger UI:** `https://localhost:7213/swagger`
- **OpenAPI JSON:** `https://localhost:7213/openapi/v1.json`

Swagger UI allows developers to explore the available API endpoints and test requests directly from the browser.

> Note: Replace the URL and port with the values displayed by your application if they differ.

---

## Validation and Error Handling

The application applies validation and error-handling mechanisms across the API:

- Data annotations and DTO validation for incoming requests.
- Automatic model validation responses using `ValidationProblemDetails`.
- Centralized exception handling through `ExceptionMiddleware`.
- HTTP request logging through `RequestLoggingMiddleware`.
- Enum values serialized as strings in JSON.
- Business-rule validation handled within the service layer.

---

## Project Status

This project is developed as a backend School Management System, demonstrating layered application design, REST API development, database modeling, authentication, authorization, and business logic implementation using the .NET ecosystem.

---

## Project Documentation

- [Project Presentation (PDF)](docs/SchoolManagementSystem-Presentation.pdf)