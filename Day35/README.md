# DoctorCare – Doctor Appointment Management System

A full-stack web application for browsing doctors, booking appointment slots, and managing clinic operations. It has an **ASP.NET Core (.NET 10) Web API** backend with SQL Server and an **Angular 21** frontend.

## Features

**Patients**
- Register and sign in (JWT authentication)
- Browse specialties and doctors
- View a doctor's available slots and book an appointment
- View appointment history and details, and cancel appointments
- Manage profile

**Admin**
- Dashboard with summary statistics
- Manage specialties and doctors (add, edit, delete)
- Create and remove doctor availability slots
- View a doctor's appointments and mark them as completed

## Tech Stack

| Layer     | Technology |
|-----------|------------|
| Frontend  | Angular 21 (standalone components, lazy-loaded routes), TypeScript 5.9, RxJS |
| Backend   | ASP.NET Core Web API (.NET 10), Entity Framework Core 10 |
| Database  | SQL Server (SQL Express by default) |
| Auth      | JWT Bearer tokens |

## Project Structure

```
DoctorCare/
├── Doctorcare/                 # ASP.NET Core Web API
│   ├── Controllers/            # Auth, Doctors, Specialties, Availability, Appointments, Patients, Dashboard
│   ├── Services/               # Business logic (Interfaces + Implementations)
│   ├── Repositories/           # Data access layer
│   ├── Models/                 # Entities and enums
│   ├── DTOs/                   # Request/response objects
│   ├── Data/                   # DbContext and DbSeeder
│   ├── Middleware/             # Global exception handling
│   ├── Helpers/                # JWT token generator
│   ├── Exceptions/             # Custom exceptions
│   └── Migrations/             # EF Core migrations
└── doctorcare-frontend/        # Angular client
    └── src/app/
        ├── core/               # Services, models, guards, interceptors, utils
        ├── features/           # auth, doctors, specialties, appointments, profile, admin
        └── shared/             # Shared pipes and form helpers
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server Express
- Node.js `20.19+`, `22.12+` or `24+`
- Angular CLI (optional): `npm install -g @angular/cli`

## Getting Started

### 1. Backend

```bash
cd Doctorcare
```

Update the connection string in `appsettings.json` if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=DoctorCareDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Apply migrations and run the API:

```bash
dotnet ef database update
dotnet run --launch-profile http
```

The API runs at `http://localhost:5221` (HTTPS profile: `https://localhost:7007`).
On first start, the database is seeded with sample specialties and a default admin account.

### 2. Frontend

```bash
cd doctorcare-frontend
npm install
npm start
```

Open **http://localhost:4200**. API calls to `/api` are proxied to the backend through `proxy.conf.json`. If you change the API port, update the `target` there.

## Default Admin Login

| Email                  | Password   |
|------------------------|------------|
| admin@doctorcare.com   | Admin@123  |

> Change these credentials before any real deployment.

## API Endpoints

| Resource       | Endpoints |
|----------------|-----------|
| Auth           | `POST /api/auth/register`, `POST /api/auth/login` |
| Specialties    | `GET /api/specialties`, `GET /api/specialties/{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Doctors        | `GET /api/doctors`, `GET /api/doctors/{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Availability   | `GET/POST /api/doctors/{doctorId}/availability`, `DELETE /api/doctors/{doctorId}/availability/{slotId}` |
| Appointments   | `POST /api/appointments`, `GET /patient/{patientId}`, `GET /doctor/{doctorId}`, `GET /{id}`, `PATCH /{id}/cancel`, `PATCH /{id}/complete` |
| Patients       | `GET /api/patients/{id}` |
| Dashboard      | `GET /api/dashboard/summary` |

## Configuration

| Setting | Location | Purpose |
|---------|----------|---------|
| `ConnectionStrings:DefaultConnection` | `Doctorcare/appsettings.json` | SQL Server connection |
| `Jwt:Key`, `Issuer`, `Audience`, `ExpiryMinutes` | `Doctorcare/appsettings.json` | JWT settings |
| `apiUrl`, `openAdminPages`, `currency` | `doctorcare-frontend/src/app/core/config.ts` | Frontend settings |

## Build for Production

```bash
# Backend
dotnet publish -c Release

# Frontend
cd doctorcare-frontend
npm run build      # output in dist/
```

Serve the frontend and API from one origin (or set `apiUrl` in `config.ts` and restrict CORS), and make sure the web server returns `index.html` for unknown paths.

## Author

Devadharshini
