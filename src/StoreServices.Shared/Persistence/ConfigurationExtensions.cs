using Microsoft.Extensions.Configuration;

namespace StoreServices.Shared.Persistence;

public static class ConfigurationExtensions
{
    private const string ConnectionName = "DatabaseConnection";

    public static string GetDatabaseConnection(this IConfiguration configuration)
    {
        return configuration.GetConnectionString(ConnectionName)
               ?? throw new InvalidOperationException(
                   $"ConnectionStrings:{ConnectionName} is not configured. See the README.");
    }
}
