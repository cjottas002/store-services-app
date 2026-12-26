using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StoreServices.Api.Book.Application.Features.Books.Dtos;
using StoreServices.Api.Book.Tests._Shared;
using StoreServices.Shared.Dtos;

namespace StoreServices.Api.Book.Tests.Controllers;

public sealed class BookMaterialControllerTests : IDisposable
{
    private const string Url = "/api/BookMaterial";
    private static readonly DateTime PublicationDate = new(2020, 1, 1);
    private static readonly Guid AuthorId = Guid.NewGuid();

    private readonly BookApiFactory _factory = new();
    private readonly HttpClient _client;

    public BookMaterialControllerTests()
    {
        _client = _factory.CreateClient();
    }

    public static TheoryData<object, string> InvalidBooks => new()
    {
        { new { Title = "", PublicationDate, AuthorBook = AuthorId }, "Title" },
        { new { Title = "Dune", AuthorBook = AuthorId }, "PublicationDate" },
        { new { Title = "Dune", PublicationDate }, "AuthorBook" },
        { new { Title = "Dune", PublicationDate, AuthorBook = Guid.Empty }, "AuthorBook" }
    };

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Create_ValidBook_CanBeRetrievedWithReturnedId()
    {
        // Arrange: Se preparan los datos completos de un libro.
        var request = new { Title = "Dune", PublicationDate, AuthorBook = AuthorId };

        // Act: Se crea y se consulta con el id devuelto.
        var response = await _client.PostAsJsonAsync(Url, request, TestContext.Current.CancellationToken);
        var created = await response.Content.ReadFromJsonAsync<CreatedDto<Guid>>(TestContext.Current.CancellationToken);
        var book = await _client.GetFromJsonAsync<BookMaterialDto>($"{Url}/{created!.Id}", TestContext.Current.CancellationToken);

        // Assert: Se confirma la creación y se conservan los datos.
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(new BookMaterialDto(created.Id, "Dune", PublicationDate, AuthorId), book);
    }

    [Theory(DisableDiscoveryEnumeration = true)]
    [MemberData(nameof(InvalidBooks))]
    public async Task Create_MissingData_ReturnsBadRequestAndSavesNothing(object request, string invalidField)
    {
        // Arrange: El caso omite uno de los datos obligatorios.

        // Act: Se intenta crear el libro.
        var response = await _client.PostAsJsonAsync(Url, request, TestContext.Current.CancellationToken);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        var books = await _client.GetFromJsonAsync<List<BookMaterialDto>>(Url, TestContext.Current.CancellationToken);

        // Assert: La respuesta señala el campo y no se guarda ningún libro.
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([invalidField], problem!.Errors.Keys);
        Assert.Empty(books!);
    }

    [Fact]
    public async Task GetBooks_ReturnsAllBooks()
    {
        // Arrange: Se crean dos libros.
        foreach (var title in new[] { "Dune", "Emma" })
        {
            await _client.PostAsJsonAsync(Url, new { Title = title, PublicationDate, AuthorBook = AuthorId },
                TestContext.Current.CancellationToken);
        }

        // Act: Se pide la lista.
        var books = await _client.GetFromJsonAsync<List<BookMaterialDto>>(Url, TestContext.Current.CancellationToken);

        // Assert: Aparecen ambos.
        Assert.Equal(["Dune", "Emma"], books!.Select(book => book.Title).Order());
    }

    [Fact]
    public async Task GetBook_Unknown_ReturnsNotFound()
    {
        // Arrange: No hay ningún libro.

        // Act: Se pide uno por un id cualquiera.
        var response = await _client.GetAsync($"{Url}/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        // Assert: No existe, pero no es un error del servidor.
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
