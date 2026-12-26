using Microsoft.Extensions.Options;
using Ocelot.Configuration.File;

namespace StoreServices.Api.Gateway.Configuration;

/// <summary>
/// Sustituye el nombre lógico que ocelot.json usa como host ('Authors', 'Books'…) por la dirección
/// configurada en Services. Así las mismas rutas sirven en local y en Docker.
/// </summary>
public class DownstreamServicesConfiguration(IConfiguration configuration) : IPostConfigureOptions<FileConfiguration>
{
    public void PostConfigure(string? name, FileConfiguration options)
    {
        foreach (var hostAndPort in options.Routes.SelectMany(route => route.DownstreamHostAndPorts))
        {
            var address = GetAddress(hostAndPort.Host);

            hostAndPort.Host = address.Host;
            hostAndPort.Port = address.Port;
        }
    }

    private Uri GetAddress(string service)
    {
        return configuration.GetValue<Uri>($"Services:{service}")
               ?? throw new InvalidOperationException($"Services:{service} is not configured.");
    }
}
