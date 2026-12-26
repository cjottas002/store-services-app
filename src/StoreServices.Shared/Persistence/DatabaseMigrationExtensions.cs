using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace StoreServices.Shared.Persistence;

public static class DatabaseMigrationExtensions
{
    private const int MaxAttempts = 10;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Aplica las migraciones pendientes. Reintenta mientras la base arranca y, si no responde, impide que la API se inicie.
    /// </summary>
    public static async Task MigrateDatabaseAsync<TContext>(this WebApplication app) where TContext : DbContext
    {
        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TContext>();

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await context.Database.MigrateAsync();
                return;
            }
            catch (Exception exception) when (attempt < MaxAttempts)
            {
                app.Logger.LogWarning(exception,
                    "Database migration failed (attempt {Attempt} of {MaxAttempts})", attempt, MaxAttempts);
                await Task.Delay(RetryDelay);
            }
        }
    }
}
