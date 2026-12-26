using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;
using StoreServices.Api.ShoppingCart.Persistence;
using StoreServices.Api.ShoppingCart.Tests._Shared;
using StoreServices.Shared.Dtos;

namespace StoreServices.Api.ShoppingCart.Tests.Controllers;

public sealed class ShoppingCartControllerTests : IDisposable
{
    private const string Url = "/api/ShoppingCart";
    private static readonly DateTime CreationDate = new(2026, 1, 1);

    private readonly ShoppingCartApiFactory _factory = new();
    private readonly HttpClient _client;

    public ShoppingCartControllerTests()
    {
        _client = _factory.CreateClient();
    }

    public static TheoryData<object> InvalidCarts => new()
    {
        new { },
        new { SessionCreationDate = CreationDate },
        new { SessionCreationDate = CreationDate, ProductList = Array.Empty<Guid>() },
        new { SessionCreationDate = CreationDate, ProductList = new[] { Guid.Empty } },
        new { SessionCreationDate = CreationDate, ProductList = new[] { "abc" } },
        new { ProductList = new[] { Guid.NewGuid() } }
    };

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Create_ValidCart_CanBeRetrievedWithItsBooks()
    {
        // Arrange: Book API conoce los dos libros del carrito.
        var dune = new BookDto(Guid.NewGuid(), "Dune", new DateTime(1965, 8, 1), Guid.NewGuid());
        var emma = new BookDto(Guid.NewGuid(), "Emma", new DateTime(1815, 12, 23), Guid.NewGuid());
        SetupBook(dune);
        SetupBook(emma);

        // Act: Se crea el carrito y se consulta con el id devuelto.
        var response = await CreateCartAsync(dune.LibraryMaterialId, emma.LibraryMaterialId);
        var cart = await GetCreatedCartAsync(response);

        // Assert: Contiene los datos de ambos libros, en el orden en que se añadieron.
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(CreationDate, cart.SessionCreationDate);
        Assert.Equal(
            [
                new CartDetailDto(dune.LibraryMaterialId, dune.Title, dune.AuthorBook, dune.PublicationDate, true),
                new CartDetailDto(emma.LibraryMaterialId, emma.Title, emma.AuthorBook, emma.PublicationDate, true)
            ],
            cart.Products);
    }

    [Fact]
    public async Task GetCart_UnavailableBook_IsShownAsUnavailable()
    {
        // Arrange: Book API solo devuelve uno de los dos libros.
        var dune = new BookDto(Guid.NewGuid(), "Dune", new DateTime(1965, 8, 1), Guid.NewGuid());
        var missingId = Guid.NewGuid();
        SetupBook(dune);

        // Act: Se consulta un carrito con ambos.
        var cart = await GetCreatedCartAsync(await CreateCartAsync(dune.LibraryMaterialId, missingId));

        // Assert: El que falta sigue en el carrito, marcado como no disponible.
        Assert.Equal([true, false], cart.Products.Select(product => product.IsAvailable));
        Assert.Equal(new CartDetailDto(missingId, null, null, null, false), cart.Products[1]);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(InvalidCarts))]
    public async Task Create_InvalidCart_ReturnsBadRequestAndSavesNothing(object request)
    {
        // Arrange: Al caso le faltan datos o contiene un id de libro no válido.

        // Act: Se intenta crear el carrito.
        var response = await _client.PostAsJsonAsync(Url, request, TestContext.Current.CancellationToken);

        // Assert: Se rechaza y no queda un carrito vacío guardado.
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CartContext>();
        Assert.False(await context.CartSession.AnyAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetCart_Unknown_ReturnsNotFound()
    {
        // Arrange: No hay ningún carrito.

        // Act: Se pide uno por un id cualquiera.
        var response = await _client.GetAsync($"{Url}/99", TestContext.Current.CancellationToken);

        // Assert: No existe, pero no es un error del servidor.
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private void SetupBook(BookDto book)
    {
        _factory.BooksService
            .Setup(service => service.GetBookAsync(book.LibraryMaterialId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);
    }

    private Task<HttpResponseMessage> CreateCartAsync(params Guid[] productIds)
    {
        return _client.PostAsJsonAsync(Url, new { SessionCreationDate = CreationDate, ProductList = productIds },
            TestContext.Current.CancellationToken);
    }

    private async Task<CartDto> GetCreatedCartAsync(HttpResponseMessage response)
    {
        var created = await response.Content.ReadFromJsonAsync<CreatedDto<int>>(TestContext.Current.CancellationToken);
        var cart = await _client.GetFromJsonAsync<CartDto>($"{Url}/{created!.Id}", TestContext.Current.CancellationToken);

        return cart!;
    }
}
