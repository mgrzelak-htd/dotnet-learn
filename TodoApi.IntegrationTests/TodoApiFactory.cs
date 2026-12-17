using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Respawn;
using Testcontainers.MsSql;

namespace TodoApi.IntegrationTests;

/// <summary>Starts one SQL Server container and one in-memory app for the whole test collection.</summary>
public sealed class TodoApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _db = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();
    private Respawner? _respawner;

    public async ValueTask InitializeAsync()
    {
        await _db.StartAsync();

        // Creating the client boots the app; in Development it applies EF migrations on startup.
        using var _ = CreateClient();

        await using var connection = new SqlConnection(_db.GetConnectionString());
        await connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            TablesToIgnore = ["__EFMigrationsHistory"],
        });
    }

    /// <summary>Wipes all data; call before each test.</summary>
    public async Task ResetDatabaseAsync()
    {
        await using var connection = new SqlConnection(_db.GetConnectionString());
        await connection.OpenAsync();
        await _respawner!.ResetAsync(connection);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:TodoDb", _db.GetConnectionString());

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _db.DisposeAsync();
    }
}
