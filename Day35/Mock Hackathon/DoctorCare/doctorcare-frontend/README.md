# DoctorCare Frontend

Angular 21 + TypeScript client for the DoctorCare ASP.NET Core API.

## Run

Needs Node.js 20.19+, 22.12+ or 24+.

1. Apply the backend changes below, then start the API.
2. Set `target` in `proxy.conf.json` to your API address (see `Properties/launchSettings.json`).
   If the API redirects HTTP to HTTPS, use the `https://` address.
   `secure: false` accepts the local development certificate; use it only for localhost.
3. In this folder:

```bash
npm install
npm start
```

4. Open http://localhost:4200

`npm run build` writes a production build to `dist/`. The proxy works only with `npm start`.
For deployment, serve the app and API from one origin, or set `apiUrl` in
`src/app/core/config.ts` and enable CORS in the API. The web server must also
return `index.html` for unknown paths.

### First-time data

Register a user, then use the Admin bar: add a specialty, add a doctor, add slots.
After that, book a slot from the Doctors page.

## Backend changes

These come from reading the DTOs, models and controllers.

### 1. Fix a typo (compile error)

In `RegisterRequest.cs` a `]` is missing:

```csharp
[Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = "";
```

### 2. Handle JSON cycles in `Program.cs`

Controllers return entities with navigation properties that point back to each other
(Specialty -> Doctors -> Specialty). With default settings, serialization throws.
If your `Program.cs` does not already handle this, change the `AddControllers` line:

```csharp
using System.Text.Json.Serialization;

builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
```

Do not use `ReferenceHandler.Preserve` (it changes the JSON shape), and keep enums
as numbers (no `JsonStringEnumConverter`).

### 3. Stop returning password hashes

Appointment endpoints include `Patient`, so `PasswordHash` is sent to the browser.
In `Models/Patient.cs`:

```csharp
[System.Text.Json.Serialization.JsonIgnore]
[Required] public string PasswordHash { get; set; } = "";
```

### 4. Security limits (before any real use)

- No controller has `[Authorize]`, so anyone can call any endpoint, including admin ones.
  The route guards here only control what the UI shows.
- `patientId` comes from the query string or route, so one user can read or book as another.
  Take it from the JWT claims instead.
- Passwords use plain SHA-256. Use ASP.NET Identity's `PasswordHasher`.

## Configuration (`src/app/core/config.ts`)

| Setting | Meaning |
|---|---|
| `apiUrl` | API base path |
| `openAdminPages` | `true`: all signed-in users see Admin pages. `false`: only a JWT with the Admin role |
| `currency` | Currency for fees (default `INR`) |

## Pages and endpoints

| Route | Endpoints used |
|---|---|
| `/register`, `/login` | `POST /api/auth/register`, `POST /api/auth/login` |
| `/specialties` | `GET /api/specialties` |
| `/doctors` | `GET /api/doctors?specialtyId=`, `GET /api/specialties` |
| `/doctors/:id` | `GET /api/doctors/{id}`, `GET /api/doctors/{id}/availability`, `POST /api/appointments?patientId=` |
| `/appointments` | `GET /api/appointments/patient/{id}`, `PATCH /api/appointments/{id}/cancel` |
| `/appointments/:id` | `GET /api/appointments/{id}`, `PATCH .../cancel` |
| `/profile` | `GET /api/patients/{id}` |
| `/admin/dashboard` | `GET /api/dashboard/summary` |
| `/admin/specialties` | `GET`, `POST`, `PUT`, `DELETE /api/specialties` |
| `/admin/doctors` | `GET`, `POST`, `PUT`, `DELETE /api/doctors` |
| `/admin/slots` | `GET`, `POST`, `DELETE /api/doctors/{id}/availability` |
| `/admin/appointments` | `GET /api/appointments/doctor/{id}`, `PATCH .../complete`, `PATCH .../cancel` |

## Behaviour to know

- Times are sent to the API as UTC and shown in the browser's local time.
- Date filters run in the browser, so they follow the local calendar day.
- The slot list shows only open, future slots because that is all the API returns.
- Payment status is display-only: the API has no payment endpoint.

## Structure

```
src/app
├── core       models, services, guards, interceptor, utils, config
├── features   auth, doctors, specialties, appointments, profile, admin
└── shared     pipes, form helpers
```
