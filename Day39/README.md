# Enrollora – Student & Course Enrollment Management System

Enrollora is a full-stack web application where students register, get approved by an administrator, browse courses, enroll in them, and request cancellations. Administrators manage students, courses, enrollments, and cancellation requests from a dashboard.

This version (Day 39) builds on the original Enrollora project and adds an **automated test suite** for the backend: unit tests, database tests, and API integration tests.

## Features

### Student
- Self-registration (account stays **Pending** until an admin approves it)
- Login with JWT authentication
- View and update own profile
- Browse available courses and enroll (capacity-aware)
- View own enrollments
- Request cancellation of an enrollment and track its status

### Administrator
- Dashboard with summary statistics
- Approve or reject student registrations
- Manage students and courses
- View all enrollments, filtered by student or course
- Approve or reject cancellation requests

## Tech Stack

| Layer          | Technology |
|----------------|------------|
| Frontend       | Angular 22 (standalone components, lazy-loaded routes), TypeScript, Bootstrap 5, RxJS, Vitest |
| Backend        | ASP.NET Core Web API (.NET 10), Entity Framework Core 10 |
| Database       | SQL Server / SQL Server Express |
| Authentication | JWT Bearer with role-based authorization (`Administrator`, `Student`) |
| API Docs       | Swagger (Swashbuckle) |
| Testing        | xUnit, Moq, SQLite in-memory, `WebApplicationFactory` (Microsoft.AspNetCore.Mvc.Testing) |

## Project Structure

```
Enrollora/
├── Enrollora_Backend/Enrollora/
│   ├── Enrollora.sln
│   ├── src/Enrollora.Api/            # Web API
│   │   ├── Controllers/
│   │   ├── Services/
│   │   ├── Repositories/
│   │   ├── Models/
│   │   ├── DTOs/
│   │   ├── Data/                     # DbContext and DbSeeder
│   │   ├── Middleware/
│   │   └── Migrations/
│   └── tests/Enrollora.Tests/        # Test project
│       ├── Services/                 # AuthService unit tests (Moq)
│       ├── Repositories/             # Repository + constraint tests (SQLite)
│       ├── Integration/              # API tests (WebApplicationFactory)
│       ├── Data/                     # SQLite test database helper
│       └── Infrastructure/           # EnrolloraApiFactory
└── enrollora-ui/                     # Angular client
    └── src/app/
        ├── core/                     # Auth, guards, interceptor
        ├── layouts/                  # Admin and student layouts
        ├── features/                 # auth, admin, student, enrollments, home
        └── shared/
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express / Developer / Standard
- Node.js 20.19+, 22.12+ or 24+

## Getting Started

### Backend

```bash
cd Enrollora_Backend/Enrollora
dotnet restore
dotnet ef database update --project src/Enrollora.Api --startup-project src/Enrollora.Api
dotnet run --project src/Enrollora.Api
```

- Configure the connection string and JWT settings in `src/Enrollora.Api/appsettings.json`.
- The API runs at `https://localhost:52546` (HTTP: `http://localhost:52547`), and Swagger is at `/swagger`.
- On first start, the database is migrated and a default admin is seeded.

### Frontend

```bash
cd enrollora-ui
npm install
npm start
```

Open **http://localhost:4200**. The API URL is set in `src/environments/environment.ts`.

## Default Admin Login

| Email                  | Password  |
|------------------------|-----------|
| admin@enrollora.local  | Admin@123 |

Change these (and the JWT key) before any real deployment.

## Testing

Run all backend tests from `Enrollora_Backend/Enrollora`:

```bash
dotnet test tests/Enrollora.Tests/Enrollora.Tests.csproj
```

### What is covered

**1. Unit tests: `AuthService` (xUnit + Moq)**
- Registration creates a *Pending* student, normalizes and trims input, and rejects duplicate student/admin emails
- Failures in hashing, adding, or saving propagate correctly
- Login returns tokens for active admins and approved students
- Login is rejected for unknown accounts, wrong passwords, inactive admins, and *Pending* or *Rejected* students (with the proper messages)

**2. Database tests: EF Core + SQLite in-memory**
- Repository create, read, update, and delete, plus tracking and no-tracking queries
- Loading of Enrollment → Student/Course and CancellationRequest relationships
- Foreign-key restrictions (students/courses referenced by enrollments cannot be deleted)
- Unique constraints on student and admin emails
- Check constraints for invalid age, CGPA, course capacity, and fees

**3. API integration tests: `WebApplicationFactory`**
- Registration: valid request, invalid model, duplicate email
- Login: seeded admin, invalid credentials, invalid model
- Protected endpoints: unauthenticated access returns `401`; a student token on admin endpoints returns `403`; admin token returns courses, dashboard summary, and `404` problem responses
- A student token can read its own profile (`/api/students/me`)

## Business Rules

- Only approved students can log in and enroll.
- Inactive courses cannot receive new enrollments.
- Duplicate active enrollment in the same course is blocked.
- Course capacity is checked inside a `Serializable` SQL transaction.
- Only one pending cancellation request is allowed per enrollment.
- Approving a cancellation frees the seat, and rejecting it keeps the enrollment *Active*.
- Cancelled enrollments stay in history, and deleting a course only deactivates it.

## API Overview

| Resource | Endpoints | Access |
|----------|-----------|--------|
| Auth | `POST /api/auth/register`, `POST /api/auth/login` | Public |
| Students | `GET /api/students`, `GET /{id}`, `PUT /{id}`, `PUT /{id}/approve`, `PUT /{id}/reject`, `DELETE /{id}` | Admin |
| Student profile | `GET/PUT /api/students/me` | Student |
| Courses | `GET /api/courses`, `GET /{id}` | Admin, Student |
| Courses (manage) | `POST`, `PUT /{id}`, `DELETE /{id}` | Admin |
| Enrollments | `GET /api/enrollments`, `/student/{id}`, `/course/{id}` | Admin |
| Enrollments (student) | `GET /api/enrollments/my`, `POST /api/enrollments` | Student |
| Cancellations | `POST /api/enrollments/{id}/cancellation-request`, `GET /api/cancellation-requests/my` | Student |
| Cancellations (review) | `GET /api/cancellation-requests`, `PUT /{id}/approve`, `PUT /{id}/reject` | Admin |
| Dashboard | `GET /api/dashboard/summary` | Admin |

## Commit History (Day 39)

| Commit | Description |
|--------|-------------|
| `70bff0bc` | Add Enrollora project |
| `886978da` | Add xUnit unit tests for AuthService |
| `c93bef49` | Replace EF InMemory tests with Moq-based AuthService tests |
| `bd7084a7` | Add SQLite in-memory database tests for EF Core |
| `5ee2cd6b` | Add WebApplicationFactory integration tests for the API |

## Author

Devadharshini
