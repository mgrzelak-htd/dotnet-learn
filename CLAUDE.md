# dotnet-learn

Learning repo for .NET (net11.0).

- `dotnet-learn.slnx` - solution
- `HelloWorld/` - console hello world
- `.editorconfig` / `Directory.Build.props` - style + analyzer rules (warnings are errors in Release/CI). Check: `dotnet format --verify-no-changes`, fix: `dotnet format`
- `docker-compose.yml` - SQL Server (`docker compose up -d`, port 1433, user `sa`, password from `DB_PASSWORD` in `.env`, see `.env.example`)
- `global.json` - opts `dotnet test` into Microsoft.Testing.Platform (required by xUnit v3)
- `TodoApi.UnitTests/` - xUnit v3 unit tests (validators), no Docker needed
- `TodoApi.IntegrationTests/` - `WebApplicationFactory<Program>` + Testcontainers SQL Server (needs Docker, uses `mssql/server:2025-latest`) + Respawn (DB reset per test)
- `TodoApi/` - todo REST API (see `TodoApi/CLAUDE.md`, ONLY when working on it or requiring info about the project)

## Tests

- All: `dotnet test --solution dotnet-learn.slnx`; unit only: `dotnet test --project TodoApi.UnitTests`
- Naming: `MethodName_StateUnderTest_ExpectedBehavior` (CA1707 is disabled for `*Tests` in `.editorconfig`)
