using System.Net;
using StoreServices.Api.Gateway.Tests._Shared;

namespace StoreServices.Api.Gateway.Tests;

public class RoutesTests(GatewayFixture gateway) : IClassFixture<GatewayFixture>
{
    [Theory]
    [InlineData("GET", "/Author", "Authors GET /api/Author")]
    [InlineData("POST", "/Author", "Authors POST /api/Author")]
    [InlineData("GET", "/Author/a1", "Authors GET /api/Author/a1")]
    [InlineData("GET", "/Book", "Books GET /api/BookMaterial")]
    [InlineData("POST", "/Book", "Books POST /api/BookMaterial")]
    [InlineData("GET", "/Book/b1", "Books GET /api/BookMaterial/b1")]
    [InlineData("POST", "/ShoppingCart", "ShoppingCarts POST /api/ShoppingCart")]
    [InlineData("GET", "/ShoppingCart/1", "ShoppingCarts GET /api/ShoppingCart/1")]
    public async Task Route_IsForwardedToItsService(string method, string path, string expected)
    {
        // Arrange: Cada servicio simulado responde con su nombre y la petición que recibe.
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        // Act: Se llama a través del gateway.
        using var response = await gateway.Client.SendAsync(request, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        // Assert: La petición llega al servicio y a la ruta que le corresponden.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, body);
    }

    [Theory]
    [InlineData("PUT", "/Book")]
    [InlineData("DELETE", "/Book/b1")]
    public async Task UnsupportedOperation_ReturnsNotFound(string method, string path)
    {
        // Arrange: Ninguna API ofrece esta operación.
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        // Act: Se llama a través del gateway.
        using var response = await gateway.Client.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert: El gateway no la anuncia.
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
