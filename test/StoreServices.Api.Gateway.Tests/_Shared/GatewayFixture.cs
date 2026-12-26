using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace StoreServices.Api.Gateway.Tests._Shared;

/// <summary>Arranca el gateway con sus rutas reales, dirigidas a servicios simulados.</summary>
public sealed class GatewayFixture : IAsyncLifetime
{
    private static readonly string[] Services = ["Authors", "Books", "ShoppingCarts"];

    private readonly List<DownstreamStub> _stubs = [];
    private WebApplicationFactory<Program>? _factory;

    public HttpClient Client { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));

        foreach (var service in Services)
        {
            var stub = await DownstreamStub.StartAsync(service);
            _stubs.Add(stub);
            _factory = _factory.WithWebHostBuilder(builder => builder.UseSetting($"Services:{service}", stub.Url));
        }

        Client = _factory.CreateClient();
    }

    public async ValueTask DisposeAsync()
    {
        if (_factory is not null)
            await _factory.DisposeAsync();

        foreach (var stub in _stubs)
        {
            await stub.DisposeAsync();
        }
    }
}
