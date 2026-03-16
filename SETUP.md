# Banday Backend — Setup Guide

## Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [Firebase project](https://console.firebase.google.com/) with Phone Auth enabled

---

## 1. Clone and restore

```bash
cd banday-backend
dotnet restore
```

---

## 2. Firebase Service Account

1. Firebase Console → Project Settings → Service Accounts → Generate new private key
2. Rename the downloaded file to `firebase-service-account.json`
3. Place it in `src/Banday.API/`
4. **Do NOT commit this file** (already in `.gitignore`)

---

## 3. Database

Create the PostgreSQL database:
```sql
CREATE DATABASE banday_dev;
```

Update `appsettings.Development.json` with your postgres password.

Run EF Core migrations (first time):
```bash
cd src/Banday.API
dotnet ef migrations add InitialCreate --project ../Banday.Infrastructure
dotnet ef database update --project ../Banday.Infrastructure
```

---

## 4. Run

```bash
cd src/Banday.API
dotnet run
```

Swagger UI: http://localhost:5000/swagger

---

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| POST | `/api/auth/verify-otp` | Firebase OTP → JWT |
| POST | `/api/auth/complete-profile` | Fill profile after first login |
| GET | `/api/users/me` | Current user profile |
| GET | `/api/workers/nearby` | Nearby available workers |
| POST | `/api/workers/location` | Worker GPS ping |
| PATCH | `/api/workers/availability` | Toggle worker online/offline |
| POST | `/api/bookings` | Create on-demand booking |
| POST | `/api/bookings/{id}/respond` | Worker accept/decline |
| POST | `/api/bookings/{id}/start` | Client starts job |
| POST | `/api/bookings/{id}/end` | Client ends job |
| POST | `/api/bookings/{id}/cancel` | Cancel booking |
| GET | `/api/bookings/history` | Booking history |
| POST | `/api/scheduled-jobs` | Employer posts scheduled job |
| GET | `/api/scheduled-jobs/nearby` | Worker browses open slots |
| GET | `/api/scheduled-jobs/my-schedule` | Worker's confirmed jobs |
| POST | `/api/scheduled-jobs/{id}/accept` | Worker accepts slot |
| DELETE | `/api/scheduled-jobs/{id}` | Employer cancels job |
| POST | `/api/ratings` | Submit review |

## SignalR Hubs

| Path | Purpose |
|------|---------|
| `/hubs/jobs` | Live job broadcast to workers |
| `/hubs/location` | Worker GPS streaming to client |
| `/hubs/scheduled-jobs` | Slot fill progress to employer |

Connect with JWT in query string: `?access_token=<jwt>`

---

## Architecture

```
Banday.Domain        — Entities, Enums (no dependencies)
Banday.Application   — MediatR handlers, interfaces, DTOs
Banday.Infrastructure — EF Core, Repositories, Firebase Auth, SignalR notifier
Banday.API           — Controllers, Hubs, Program.cs
```
