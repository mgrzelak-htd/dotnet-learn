# TodoApi

REST API for managing todos (CRUD).

- `Program.cs` - DI and pipeline
- `Endpoints/` - route mapping
- `Contracts/` - request/response DTOs
- `Models/` - entities
- `Data/` - EF Core `TodoDbContext` (SQL Server); `Migrations/` - EF migrations (applied on startup in Development)
- `Repositories/` - data access abstractions and implementations (`EfTodoRepository`)
- `TodoApi.http` - sample requests

DB: start with `docker compose up -d` from repo root; connection string `TodoDb` in `appsettings.Development.json` (password must match `DB_PASSWORD` in `.env`).
