# dotnet-learn

Learning repo for .NET (net11.0).

- `dotnet-learn.slnx` - solution
- `HelloWorld/` - console hello world
- `.editorconfig` / `Directory.Build.props` - style + analyzer rules (warnings are errors in Release/CI). Check: `dotnet format --verify-no-changes`, fix: `dotnet format`
- `docker-compose.yml` - SQL Server (`docker compose up -d`, port 1433, user `sa`, password from `DB_PASSWORD` in `.env`, see `.env.example`)
- `TodoApi/` - todo REST API (see `TodoApi/CLAUDE.md`, ONLY when working on it or requiring info about the project)
