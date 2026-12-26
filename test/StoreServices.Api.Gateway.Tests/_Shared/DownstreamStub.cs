using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace StoreServices.Api.Gateway.Tests._Shared;

/// <summary>Servicio real en un puerto libre que responde con su nombre, el método y la ruta recibidos.</summary>
public sealed class DownstreamStub : IAsyncDisposable
{
    private readonly WebApplication _app;

    private DownstreamStub(WebApplication app)
    {
        _app = app;
    }

    public string Url => _app.Urls.Single();

    public static async Task<DownstreamStub> StartAsync(string name)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        var app = builder.Build();
        app.Run(context => context.Response.WriteAsync($"{name} {context.Request.Method} {context.Request.Path}"));
        await app.StartAsync();

        return new DownstreamStub(app);
    }

    public ValueTask DisposeAsync()
    {
        return _app.DisposeAsync();
    }
}
