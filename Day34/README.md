# Enrollora – Student & Course Enrollment Management System

Enrollora is a full-stack web application where students register, get approved by an administrator, browse courses, enroll in them, and request cancellations. Administrators manage students, courses, enrollments, and cancellation requests from a dashboard.

It has an **ASP.NET Core (.NET 10) Web API** backend with SQL Server and an **Angular 22** frontend.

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
- Manage students (view, edit, delete)
- Manage courses (create, edit, deactivate)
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

## Project Structure

```
Enrollora/
├── Enrollora_Backend/
│   └── Enrollora/
│       ├── Enrollora.sln
│       └── src/Enrollora.Api/
│           ├── Controllers/     # Auth, Students, Courses, Enrollments, CancellationRequests, Dashboard
│           ├── Services/        # Business logic
│           ├── Repositories/    # Generic repository
│           ├── Models/          # Student, Course, Enrollment, CancellationRequest, AdminUser, Enums
│           ├── DTOs/            # Request/response contracts
│           ├── Data/            # DbContext and DbSeeder
│           ├── Middleware/      # Global exception handler
│           └── Migrations/      # EF Core migrations
└── enrollora-ui/
    └── src/app/
        ├── core/                # Auth service, token service, guards, interceptor
        ├── layouts/             # Admin and student layouts
        ├── features/
        │   ├── home/
        │   ├── auth/            # Login, register
        │   ├── admin/           # Dashboard, students, courses, cancellation requests
        │   ├── enrollments/     # Admin enrollment list, student available courses / my enrollments
        │   └── student/         # Dashboard, profile, cancellation requests
        └── shared/              # Shared models
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server Express / Developer / Standard
- Node.js 20.19+, 22.12+ or 24+
- Angular CLI (optional): `npm install -g @angular/cli`

## Getting Started

### 1. Backend

```bash
cd Enrollora_Backend/Enrollora
```

Update the connection string in `src/Enrollora.Api/appsettings.json` if needed:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EnrolloraDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Restore packages, apply migrations, and run:

```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/Enrollora.Api --startup-project src/Enrollora.Api
dotnet run --project src/Enrollora.Api
```

The API runs at `https://localhost:52546` (HTTP: `http://localhost:52547`). Swagger is available at `/swagger` in Development. On first start the database is migrated and a default admin account is seeded.

### 2. Frontend

```bash
cd enrollora-ui
npm install
npm start
```

Open **http://localhost:4200**.

The API URL is set in `src/environments/environment.ts`:

```ts
export const environment = {
  production: false,
  apiUrl: 'https://localhost:52546/api',
};
```

Update it if your API runs on a different port.

## Default Admin Login

| Email                  | Password  |
|------------------------|-----------|
| admin@enrollora.local  | Admin@123 |

These come from the `SeedAdmin` section of `appsettings.json`. Change them before any real deployment.

## Workflow

1. A student registers, and the account status is **Pending**.
2. The admin logs in and **approves** (or rejects) the student.
3. The approved student logs in, browses courses, and **enrolls**.
4. To leave a course, the student submits a **cancellation request**.
5. The admin **approves** (the seat is freed and the enrollment becomes *Cancelled*) or **rejects** it (the enrollment stays *Active*).

## Business Rules

- Only approved students can log in and enroll.
- Inactive courses cannot receive new enrollments.
- Duplicate active enrollment in the same course is blocked.
- Course capacity is checked inside a `Serializable` SQL transaction.
- Only one pending cancellation request is allowed per enrollment.
- Cancelled enrollments stay in history, and the student may enroll again later.
- Deleting a course deactivates it, which preserves enrollment history.
- A student with enrollment history cannot be hard-deleted.

## API Overview

| Resource | Endpoints | Access |
|----------|-----------|--------|
| Auth | `POST /api/auth/register`, `POST /api/auth/login` | Public |
| Students | `GET /api/students`, `GET /{id}`, `PUT /{id}`, `PUT /{id}/approve`, `PUT /{id}/reject`, `DELETE /{id}` | Admin |
| Student profile | `GET /api/students/me`, `PUT /api/students/me` | Student |
| Courses | `GET /api/courses`, `GET /{id}` | Admin, Student |
| Courses (manage) | `POST /api/courses`, `PUT /{id}`, `DELETE /{id}` | Admin |
| Enrollments | `GET /api/enrollments`, `GET /student/{id}`, `GET /course/{id}` | Admin |
| Enrollments (student) | `GET /api/enrollments/my`, `POST /api/enrollments` | Student |
| Cancellations | `POST /api/enrollments/{id}/cancellation-request`, `GET /api/cancellation-requests/my` | Student |
| Cancellations (review) | `GET /api/cancellation-requests`, `PUT /{id}/approve`, `PUT /{id}/reject` | Admin |
| Dashboard | `GET /api/dashboard/summary` | Admin |

All list endpoints support searching, filtering, sorting, and pagination (`pageNumber`, `pageSize`, max 100). See the backend README for the full list of query parameters.

## Frontend Routes

| Path | Access |
|------|--------|
| `/`, `/login`, `/register` | Public |
| `/admin/dashboard`, `/admin/students`, `/admin/courses`, `/admin/enrollments`, `/admin/cancellation-requests` | Administrator |
| `/student/dashboard`, `/student/profile`, `/student/courses`, `/student/enrollments`, `/student/cancellation-requests` | Student |

## Security Notes

- Passwords are stored as hashes and never returned by the API.
- JWT carries `NameIdentifier`, `Name`, `Email`, and `Role` claims, and the student ID is always read from the token.
- Before deploying: replace the JWT key and admin password, move secrets to environment variables or user-secrets, and restrict CORS to your deployed frontend origin.

## Author

Devadharshini
