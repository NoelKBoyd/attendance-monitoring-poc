# Attendance Monitoring System: proof of concept

Module 55-608809 Software Architecture and Design, Task 2.

Students register attendance for a teaching session from their phone, checked against the room's location. Tutors view the session register, correct a student's status with a reason, and see the correction history. Sessions open and finalise on their own: anyone still Not Recorded when a session ends becomes Absent.

## Contents

- [Structure](#structure)
- [Prerequisites](#prerequisites)
- [First run](#first-run)
- [Everyday run](#everyday-run)
- [Demo data and walkthrough](#demo-data-and-walkthrough)
- [Database and migrations](#database-and-migrations)
- [Tests and checks](#tests-and-checks)
- [Configuration](#configuration)
- [API endpoints](#api-endpoints)
- [Troubleshooting](#troubleshooting)

## Structure

```
backend/                     ASP.NET Core (.NET 10) solution, Attendance.slnx
  src/
    Attendance.Api             Controllers, request contracts, SessionLifecycleWorker, Program.cs
    Attendance.Application     Services, DTOs, interfaces, geofence strategy
    Attendance.Domain          Entities, enums, value objects, business rules
    Attendance.Infrastructure  EF Core DbContext, repositories, migrations, demo seed data, JWT issuing
  tests/
    Attendance.UnitTests       xUnit tests for domain rules and services (with fakes, no database)
    Attendance.ApiTests        API test project
frontend/                    React 19 + TypeScript + Vite single-page app
  tests/                     Playwright + axe accessibility checks (WCAG 2.2 AA)
tests/performance/           k6 load test for the 9 AM peak, its seed data and saved results
docker-compose.yml           Local PostgreSQL 17
```

The backend projects match the packages on the class diagram:

```
Attendance.Api  →  Attendance.Application  →  Attendance.Domain  ←  Attendance.Infrastructure
```

How the pieces talk during development:

```
Browser  →  Vite dev server (localhost:5173)  →  /api is forwarded to  →  ASP.NET API (localhost:5283)  →  PostgreSQL (localhost:5432)
```

Because Vite forwards `/api`, the browser sees a single origin, so no CORS set-up is needed.

## Prerequisites

| Tool | Version used | Check with |
|---|---|---|
| .NET SDK | 10.0 | `dotnet --version` |
| EF Core CLI (`dotnet-ef`) | 10.0 | `dotnet ef --version` |
| Node.js | 20.19 or later (built with 26) | `node --version` |
| Docker Desktop | any recent | `docker --version` |

Install the EF Core CLI once, if `dotnet ef` is not found:

```bash
dotnet tool install --global dotnet-ef
```

## First run

Run these from the repository root.

**1. Start the database.** Start Docker Desktop first.

```bash
docker compose up -d
```

**2. Create the tables and the demo data.** The API does not apply migrations on startup, so you must run this step yourself.

```bash
cd backend
dotnet ef database update --project src/Attendance.Infrastructure --startup-project src/Attendance.Api
```

**3. Start the API.** Leave this terminal open.

```bash
cd backend/src/Attendance.Api
dotnet run --launch-profile http
```

The API listens on `http://localhost:5283`. Within a few seconds the session worker runs for the first time. It opens the demo sessions (one Not Recorded record per enrolled student) and finalises the past one.

**4. Install and start the frontend.** Use a second terminal.

```bash
cd frontend
npm install
npm run dev
```

**5. Open the app** at http://localhost:5173 and sign in with one of the [demo accounts](#demo-accounts).

## Everyday run

```bash
docker compose up -d                                         # database
cd backend/src/Attendance.Api && dotnet run --launch-profile http   # API, terminal 1
cd frontend && npm run dev                                   # frontend, terminal 2
```

If someone added a migration since you last ran the app, run the `dotnet ef database update` command from [First run](#first-run) again.

## Demo data and walkthrough

### Demo accounts

The `AddDemoSeedData` migration adds these accounts. All of them use the password `DemoPass1!`. They are for development only.

| University ID | Name | Role |
|---|---|---|
| S1000001 | Alice Student | Student |
| S1000002 | Ben Student | Student |
| T2000001 | Taylor Tutor | Tutor |

### Demo module

The demo module is DEMO101 "Demonstration Module". Alice and Ben are enrolled on it, Taylor teaches it, and every session is in Demo Room 1 (latitude 53.3790, longitude -1.4660, 50 m radius). It has three sessions:

| Session | When (UTC) | Purpose |
|---|---|---|
| Lecture | 1 Dec 2026, 09:00–11:00 | Finished, so it shows finalised results |
| Lab | 7 Dec 2026 00:00 to 18 Dec 2026 00:00 | In progress, for live demos |
| Seminar | 12 Jan 2027, 09:00–11:00 | Upcoming |

### Walkthrough

1. **Student.** Sign in as Alice (S1000001). The *Register attendance* screen shows the demo lab. Select **Register attendance** and allow location access. Then open *View my attendance* to see the percentage and compliance status.
2. **Tutor.** Sign out and sign in as Taylor (T2000001). Open the lab from *My sessions*. Choose **Change status** for Ben, pick a status and a reason, then save. Try the reason *Other* with no explanation first: the form refuses it. Then open **History** for Ben.
3. **Keyboard only.** Tab through every screen. The focus ring must always be visible, and the focus order must follow the page.

### Testing "inside the room" from home

The room is in Sheffield, so from anywhere else registration says "outside the room". There are two ways round this:

- **Fake your location in the browser (easiest).** In Chrome DevTools, open the ⋮ menu, then *More tools* → *Sensors*. Set *Location* to latitude `53.3790` and longitude `-1.4660`, then reload the page.
- **Move the room.** Change `Latitude` and `Longitude` for the room in `backend/src/Attendance.Infrastructure/Persistence/Seed/DemoSeedData.cs`. Then add a migration and apply it (see [Database and migrations](#database-and-migrations)).

Each student gets two location attempts per session. To start the demo again from scratch, [reset the database](#reset-the-database).

## Database and migrations

The EF Core migrations are in `backend/src/Attendance.Infrastructure/Migrations`. Run every `dotnet ef` command from `backend/` with these two options:

- `--project src/Attendance.Infrastructure`: the project that holds the migrations.
- `--startup-project src/Attendance.Api`: the project that holds the connection string.

| Task | Command (run from `backend/`) |
|---|---|
| Apply all migrations | `dotnet ef database update --project src/Attendance.Infrastructure --startup-project src/Attendance.Api` |
| List migrations and which are applied | `dotnet ef migrations list --project src/Attendance.Infrastructure --startup-project src/Attendance.Api` |
| Add a migration after changing an entity, configuration or seed data | `dotnet ef migrations add <Name> --project src/Attendance.Infrastructure --startup-project src/Attendance.Api` |
| Remove the last migration, if it has not been applied | `dotnet ef migrations remove --project src/Attendance.Infrastructure --startup-project src/Attendance.Api` |
| Roll back to an earlier migration | `dotnet ef database update <MigrationName> --project src/Attendance.Infrastructure --startup-project src/Attendance.Api` |

Current migrations, in order:

1. `InitialCreate`: tables, lookup tables and indexes.
2. `AddDemoSeedData`: demo users, module, room, sessions and enrolments.
3. `AddUniqueAttemptPerRecord`: one row per attempt number per record, so a double tap cannot save two attempts.
4. `UniqueRecordPerStudentAndSession`: one attendance record per student per session.

### Reset the database

This deletes all data, including registrations and overrides, and rebuilds it from the migrations:

```bash
docker compose down -v        # -v deletes the pgdata volume
docker compose up -d
cd backend
dotnet ef database update --project src/Attendance.Infrastructure --startup-project src/Attendance.Api
```

### Look at the data

```bash
docker compose exec db psql -U attendance -d attendance
```

Useful commands inside psql: `\dt` lists the tables, and `\q` quits.

### Times are UTC

Every time is stored as PostgreSQL `timestamptz`. Npgsql refuses a `DateTime` whose `Kind` is `Local` or `Unspecified`. So code, tests, seed data and migrations always use `DateTime.UtcNow` or `DateTimeKind.Utc`. The frontend shows times in the user's own time zone.

## Tests and checks

**Backend**, from `backend/`:

```bash
dotnet build
dotnet test
```

The unit tests use in-memory fakes, so they don't need the database.

**Frontend**, from `frontend/`:

```bash
npm run lint      # oxlint
npm run build     # type check (tsc) and production build into frontend/dist
npm run preview   # serve the production build locally
```

### Accessibility (axe through Playwright)

Checks all seven screens against WCAG 2.2 Level AA on a phone (Pixel 7) and a desktop. First time only, from `frontend/`:

```bash
npx playwright install chromium
```

Then, with the API and `npm run dev` both running against the demo database:

```bash
npm run test:a11y   # expect 6 passed (3 tests x 2 devices)
```

A failure lists each violation's rule id, the element and a help link. Automated checks find only part of the WCAG problems, so the manual checks (keyboard only, screen reader, zoom, colour) are still needed.

### Load test (k6, NFR02)

500 students sign in, register and view their attendance, 100 at a time, with no pauses. Pass mark: 95% of requests under 2 seconds. It uses its own database, `attendance_perf`, so the demo data stays clean.

Install k6 once: `winget install k6 --source winget`.

Create and migrate the perf database once (PowerShell):

```powershell
docker compose exec db psql -U attendance -c "create database attendance_perf"
cd backend/src/Attendance.Infrastructure
$env:ConnectionStrings__Attendance = "Host=localhost;Port=5432;Database=attendance_perf;Username=attendance;Password=attendance_dev"
dotnet ef database update --startup-project ../Attendance.Api
```

Start the API in Release mode against it, with logging turned down:

```powershell
cd backend/src/Attendance.Api
$env:ConnectionStrings__Attendance = "Host=localhost;Port=5432;Database=attendance_perf;Username=attendance;Password=attendance_dev"
$env:Logging__LogLevel__Default = "Warning"
dotnet run -c Release --launch-profile http
```

In a second window, from the repository root, reseed and run. Reseed before **every** run: each student can register only once.

```powershell
Get-Content tests/performance/seed-perf.sql | docker compose exec -T db psql -U attendance -d attendance_perf
k6 run --summary-export tests/performance/results/run1.json tests/performance/register-peak.js > tests/performance/results/run1.txt
```

The seed file deletes and recreates the `P%` load-test students. That breaks the append-only rule on purpose: it is throwaway data in its own database.

Results on 8 Dec 2026 (one laptop running both API and k6; 1,500 requests per run, 0 failed, 2,000 of 2,000 checks passed in every run):

| Run | p(95) overall | Sign in | Register | Module attendance |
|---|---|---|---|---|
| Warm-up (cold API) | 600 ms | 611 ms | 580 ms | 334 ms |
| Run 1 | 408 ms | 443 ms | 359 ms | 333 ms |
| Run 2 | 364 ms | 405 ms | 325 ms | 242 ms |
| Run 3 | 434 ms | 480 ms | 373 ms | 271 ms |

The full k6 output for each run is in [tests/performance/results/](tests/performance/results/).

## Configuration

The development settings are in `backend/src/Attendance.Api/appsettings.Development.json`. The `http` launch profile sets `ASPNETCORE_ENVIRONMENT=Development`, so `dotnet run` picks these settings up.

| Setting | Development value | Notes |
|---|---|---|
| `ConnectionStrings:Attendance` | `Host=localhost;Port=5432;Database=attendance;Username=attendance;Password=attendance_dev` | Matches `docker-compose.yml` |
| `Jwt:Issuer` / `Jwt:Audience` | `attendance-api` / `attendance-frontend` | |
| `Jwt:SigningKey` | dev-only key | Must be replaced, and kept out of the repository, anywhere real |
| `Jwt:LifetimeMinutes` | `60` | After this, the user must sign in again |

To use a different value without editing the file, set it as an environment variable. Use a double underscore where the setting name has a colon, for example `ConnectionStrings__Attendance=...` or `Jwt__SigningKey=...`.

Other behaviour worth knowing:

- **Session worker (`SessionLifecycleWorker`).** Runs at startup and then every minute. It opens each session 5 minutes before it starts, by creating a Not Recorded record for each enrolled student. It finalises each session once it has ended, turning Not Recorded into Absent. Sessions are only opened and finalised while the API is running.
- **Sign-in storage.** The frontend keeps the token in `sessionStorage`, so closing the tab signs the user out.
- **OpenAPI.** In Development, the API description is served at http://localhost:5283/openapi/v1.json.
- **Trying the API by hand.** `backend/src/Attendance.Api/Attendance.Api.http` has requests you can send from Visual Studio or VS Code (REST Client).

## API endpoints

All routes start with `/api`. Every route except login needs a `Bearer` token from `POST /api/auth/login`. Enums are sent and received as names, such as `"AuthorisedAbsence"`.

| Method | Route | Role | Purpose |
|---|---|---|---|
| POST | `/auth/login` | none | Sign in. Returns the token, display name and roles |
| GET | `/me/open-sessions` | Student | Sessions in progress the student can register for |
| POST | `/sessions/{sessionId}/attendance` | Student | Register attendance with `{ latitude, longitude }` or `{ locationError }` |
| GET | `/me/occurrences` | Student | Modules the student is enrolled on |
| GET | `/occurrences/{occurrenceId}/attendance` | Student | Attendance percentage, compliance and per-session statuses |
| GET | `/me/sessions` | Tutor | Sessions the tutor teaches, with their state |
| GET | `/sessions/{sessionId}/register` | Tutor | Session register. 403 if not the session's tutor |
| PUT | `/attendance/{recordId}/status` | Tutor | Override a status with `{ newStatus, reason, explanation }`. 204 on success, 400 if a rule is broken |
| GET | `/attendance/{recordId}/history` | Tutor | Correction history for a record |

## Troubleshooting

| Problem | Cause and fix |
|---|---|
| API fails at startup, or the first request fails with "relation ... does not exist" | The migrations have not been applied. Run `dotnet ef database update` (see [First run](#first-run)) |
| "Failed to connect to 127.0.0.1:5432" | The database is not running. Start Docker Desktop, then run `docker compose up -d` |
| Port 5432 already in use | Another PostgreSQL is running locally. Stop it, or change the left-hand port in `docker-compose.yml` and in the connection string |
| `dotnet ef` not found | Run `dotnet tool install --global dotnet-ef`, then open a new terminal |
| Frontend shows "Could not load ..." and the Vite terminal shows proxy errors | The API is not running on port 5283. Start it with `--launch-profile http` |
| Register attendance says the session is not open | The API has not run since the session started, so the worker has not opened it. Start the API and wait up to a minute. Also check that the session is in progress (times are UTC) |
| Always "outside the room" | You are not near the demo room. See [Testing "inside the room" from home](#testing-inside-the-room-from-home) |
| `npm` reports `"node" is not recognized` in Git Bash on Windows | Run the npm commands in PowerShell or Command Prompt instead |
| Signed out unexpectedly | The token lasts 60 minutes, and closing the tab also signs you out. Sign in again |
