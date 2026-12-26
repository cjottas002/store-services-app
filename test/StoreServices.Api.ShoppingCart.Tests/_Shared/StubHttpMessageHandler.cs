namespace StoreServices.Api.ShoppingCart.Tests._Shared;

/// <summary>Responde con la función indicada y guarda la última dirección solicitada.</summary>
internal class StubHttpMessageHandler(Func<HttpResponseMessage> respond) : HttpMessageHandler
{
    public Uri? RequestUri { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        RequestUri = request.RequestUri;

        return Task.FromResult(respond());
    }
}
