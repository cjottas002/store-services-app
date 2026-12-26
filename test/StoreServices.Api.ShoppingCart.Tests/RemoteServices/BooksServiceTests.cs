using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;
using StoreServices.Api.ShoppingCart.RemoteServices;
using StoreServices.Api.ShoppingCart.Tests._Shared;

namespace StoreServices.Api.ShoppingCart.Tests.RemoteServices;

public class BooksServiceTests
{
    private static readonly Guid BookId = Guid.NewGuid();
    private static readonly Guid AuthorId = Guid.NewGuid();

    public static TheoryData<Func<HttpResponseMessage>> Failures => new()
    {
        () => new HttpResponseMessage(HttpStatusCode.NotFound),
        () => new HttpResponseMessage(HttpStatusCode.InternalServerError),
        () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("not json") },
        () => throw new HttpRequestException(),
        () => throw new TaskCanceledException()
    };

    [Fact]
    public async Task GetBook_Success_ReturnsBook()
    {
        // Arrange: Book API devuelve el libro con su formato JSON.
        var json = $$"""{"libraryMaterialId":"{{BookId}}","title":"Dune","publicationDate":"1965-08-01T00:00:00","authorBook":"{{AuthorId}}"}""";
        var handler = new StubHttpMessageHandler(() => new HttpResponseMessage
        {
            Content = new StringContent(json, null, "application/json")
        });

        // Act: Se pide el libro.
        var book = await CreateService(handler).GetBookAsync(BookId, TestContext.Current.CancellationToken);

        // Assert: Se consulta la dirección correcta y se leen todos los datos.
        Assert.Equal(new Uri($"http://books/api/BookMaterial/{BookId}"), handler.RequestUri);
        Assert.Equal(new BookDto(BookId, "Dune", new DateTime(1965, 8, 1), AuthorId), book);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(Failures))]
    public async Task GetBook_Failure_ReturnsNull(Func<HttpResponseMessage> respond)
    {
        // Arrange: El libro no existe o Book API falla de la forma que indica el caso.
        var service = CreateService(new StubHttpMessageHandler(respond));

        // Act: Se pide el libro.
        var book = await service.GetBookAsync(BookId, TestContext.Current.CancellationToken);

        // Assert: El fallo no interrumpe la consulta del carrito.
        Assert.Null(book);
    }

    [Fact]
    public async Task GetBook_CanceledByCaller_Throws()
    {
        // Arrange: El cliente ha abandonado la petición.
        var service = CreateService(new StubHttpMessageHandler(() => new HttpResponseMessage()));
        var canceled = new CancellationToken(canceled: true);

        // Act y Assert: La cancelación no se confunde con un libro no disponible.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.GetBookAsync(BookId, canceled));
    }

    private static BooksService CreateService(HttpMessageHandler handler)
    {
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://books") };

        return new BooksService(client, NullLogger<BooksService>.Instance);
    }
}
