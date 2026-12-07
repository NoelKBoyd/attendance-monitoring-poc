# Attendance Monitoring System: proof of concept

Module 55-608809 Software Architecture and Design, Task 2.

## Structure

- `backend/` ASP.NET (C#) solution, one project per package on the class diagram:
  `Attendance.Api` → `Attendance.Application` → `Attendance.Domain` ← `Attendance.Infrastructure`
- `frontend/` React + TypeScript (Vite)
- `docker-compose.yml` local PostgreSQL

## Run it

1. Start Docker Desktop, then `docker compose up -d`
2. `cd backend` then `dotnet build`
3. `cd frontend` then `npm install` and `npm run dev`

## Demo data

The `AddDemoSeedData` migration adds demo accounts (password `DemoPass1!` for all, development only):

| University id | Name | Role |
|---|---|---|
| S1000001 | Alice Student | Student |
| S1000002 | Ben Student | Student |
| T2000001 | Taylor Tutor | Tutor |

One module (DEMO101) with three sessions: a finished one (1 Dec), one in progress until 18 Dec for live demos, and an upcoming one. To test "inside radius" from home, change the room's latitude and longitude in `Persistence/Seed/DemoSeedData.cs` and add a new migration.
