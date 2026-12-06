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
