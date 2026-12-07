# ASP.NET Core MVC · Identity · EF Core · Shift scheduling

A shift-scheduling web app in ASP.NET Core MVC, built as a team graduation project at AW Academy (autumn 2021). It was made to learn a full server-side .NET stack: MVC with Razor views, ASP.NET Core Identity with Google sign-in, Entity Framework Core with SQL Server, a REST API for admin tasks, and a calendar UI.

The app is called **WorkAround**. Employees see the shifts in their workspace, take open shifts and offer their own shifts to swap. Admins manage employees and shifts through an API.

## Tech stack

| Area | Used |
|---|---|
| Framework | ASP.NET Core 5 MVC (C#), Razor views and Razor Pages |
| Auth | ASP.NET Core Identity (custom `Employee : IdentityUser` with an employment type), Google OAuth sign-in |
| Data | Entity Framework Core 5, SQL Server LocalDB, code-first migrations |
| API | `AdminApiController`: REST endpoints for shifts and employees |
| Calendar | Syncfusion EJ2 Schedule, Google Calendar API (read user events) |
| Tests | NUnit (`WorkAroundTests`) |

## What it shows

- **Domain model with relations:** `Workspace` 1–n `Employee` 1–n `Shift`, with foreign keys and migrations.
- **Identity:** a custom user class with an employment type (part-time, full-time, on-call) and external login with Google.
- **MVC + API in one app:** Razor views for employees, and JSON endpoints (GET, POST, PUT, DELETE) for the admin side.
- **Business rules:** taking an open shift, and putting your own shift up for swap so a colleague can take it (`PreviouslyTaken`).
- **Calendar:** the user's shifts and Google Calendar events shown together in one schedule view.

## Project structure

```
WorkAround/
  Areas/Identity/      scaffolded Identity pages (login, register, manage account)
  Controllers/         Home, Employee, AdminApi (+ request DTOs)
  Features/Calendar/   calendar controller (Google Calendar + shifts)
  Data/                ApplicationDbContext
  Models/              Employee, Shift, Workspace
  Migrations/
  Views/               Razor views
  wwwroot/             CSS, JS, images
WorkAroundTests/       NUnit tests
```

## Admin API

| Method | Url | |
|---|---|---|
| GET | `/AdminApi/shift` | all shifts |
| GET | `/AdminApi/shift/workspace/{workspaceId}` | shifts in a workspace |
| GET | `/AdminApi/shift/{id}` | one shift |
| POST / PUT | `/AdminApi/shift` | create / edit a shift |
| DELETE | `/AdminApi/shift/{id}` | delete a shift |
| GET | `/AdminApi/employee/{workspaceId}` | employees in a workspace |
| POST / PUT / DELETE | `/AdminApi/employee`, `/AdminApi/employee/{id}` | manage employees |

## Run it

Needs the .NET 5 SDK and SQL Server LocalDB (Visual Studio installs it).

1. Create a Google OAuth client and a Syncfusion licence key, and put them in user secrets (`dotnet user-secrets`) under `GoogleAuth:ClientId`, `GoogleAuth:ClientSecretId` and `SyncFusion:License`.
2. `dotnet ef database update` in `WorkAround/`.
3. `dotnet run` and open `https://localhost:44384`.

## Team

Built by three students at AW Academy. Git history shows each person's commits.
