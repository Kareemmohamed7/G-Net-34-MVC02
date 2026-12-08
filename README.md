# Gym Management System — ASP.NET Core MVC, three layers

A gym management system built as a three-project ASP.NET Core solution, so the presentation, business logic and data access code stay apart.

```mermaid
graph LR
  PL["PL · ASP.NET Core MVC<br/>controllers + Razor views"] --> BLL["BLL · business logic"]
  BLL --> DAL["DAL · EF Core DbContext<br/>entities + repositories"]
  DAL --> DB[("SQL Server")]
```

## Projects

| Project | What is in it |
| --- | --- |
| `GymManagementSystemMVC02.PL` | Presentation layer: `HomeController`, Razor views and layout, static assets under `wwwroot` |
| `GymManagementSystemMVC02.BLL` | Business logic layer, referenced by the presentation layer |
| `GymManagementSystemMVC02.DAL` | `GymDbContext`, the entities (`BaseEntity`, `Plan`) and a repository pattern: `IPlanRepository` with an EF Core implementation and a mock one for development |

## How the layers connect

- `Program.cs` registers the repositories in the DI container (`AddScoped<IPlanRepository, PlanRepository>()`), so the MVC layer never talks to EF Core directly.
- `PL` references `BLL`, and `BLL` references `DAL`; nothing points back the other way.
- Every entity inherits `BaseEntity` (`Id`, `CreatedAt`, `UpdatedAt`).
- `MockRepository` lets the UI run before a database is wired up.

## Stack

`.NET 9` · `ASP.NET Core MVC` · `C#` · `Entity Framework Core` · `SQL Server` · `Razor`

## Run locally

```bash
# needs the .NET SDK 9
dotnet restore
dotnet run --project GymManagementSystemMVC02.PL
```

Then open the URL printed in the console. The connection string lives in `GymManagementSystemMVC02.PL/appsettings.json`.

## Status

Early build: the three projects, the EF Core setup and the repository pattern are in place with a `Plan` entity and the public pages. Member, subscription and class modules come next.

## بالعربي

- مشروع جيم مقسّم 3 طبقات: PL (MVC) ← BLL (منطق الأعمال) ← DAL (EF Core + Repository).
- التسجيل في الـDI من `Program.cs`، وفيه Repository وهمي للتطوير قبل ما الداتابيز تتظبط.
