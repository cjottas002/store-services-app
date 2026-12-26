using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using StoreServices.Api.Author.Application.Features.Authors.Dtos;
using StoreServices.Api.Author.Tests._Shared;
using StoreServices.Shared.Dtos;

namespace StoreServices.Api.Author.Tests.Controllers;

public sealed class AuthorControllerTests : IDisposable
{
    private const string Url = "/api/Author";

    private readonly AuthorApiFactory _factory = new();
    private readonly HttpClient _client;

    public AuthorControllerTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Create_ValidAuthor_CanBeRetrievedWithReturnedId()
    {
        // Arrange: Se preparan los datos completos de un autor.
        var birthDate = new DateTime(1980, 1, 2);
        var request = new { Name = "Jose", LastName = "Luis", BirthDate = birthDate };

        // Act: Se crea y se consulta con el id devuelto.
        var response = await _client.PostAsJsonAsync(Url, request, TestContext.Current.CancellationToken);
        var created = await response.Content.ReadFromJsonAsync<CreatedDto<string>>(TestContext.Current.CancellationToken);
        var author = await _client.GetFromJsonAsync<AuthorDto>($"{Url}/{created!.Id}", TestContext.Current.CancellationToken);

        // Assert: Se confirma la creación y se conservan los datos.
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(new AuthorDto("Jose", "Luis", birthDate, created.Id), author);
    }

    [Theory]
    [InlineData(null, "Luis", "Name")]
    [InlineData(" ", "Luis", "Name")]
    [InlineData("Jose", "", "LastName")]
    public async Task Create_MissingData_ReturnsBadRequestAndSavesNothing(string? name, string? lastName, string invalidField)
    {
        // Arrange: Falta uno de los datos obligatorios.
        var request = new { Name = name, LastName = lastName };

        // Act: Se intenta crear el autor.
        var response = await _client.PostAsJsonAsync(Url, request, TestContext.Current.CancellationToken);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken);
        var authors = await _client.GetFromJsonAsync<List<AuthorDto>>(Url, TestContext.Current.CancellationToken);

        // Assert: La respuesta señala el campo y no se guarda ningún autor.
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([invalidField], problem!.Errors.Keys);
        Assert.Empty(authors!);
    }

    [Fact]
    public async Task GetAuthors_ReturnsAllAuthors()
    {
        // Arrange: Se crean dos autores.
        await _client.PostAsJsonAsync(Url, new { Name = "Ana", LastName = "Uno" }, TestContext.Current.CancellationToken);
        await _client.PostAsJsonAsync(Url, new { Name = "Eva", LastName = "Dos" }, TestContext.Current.CancellationToken);

        // Act: Se pide la lista.
        var authors = await _client.GetFromJsonAsync<List<AuthorDto>>(Url, TestContext.Current.CancellationToken);

        // Assert: Aparecen ambos.
        Assert.Equal(["Ana", "Eva"], authors!.Select(author => author.Name).Order());
    }

    [Fact]
    public async Task GetAuthor_Unknown_ReturnsNotFound()
    {
        // Arrange: No hay ningún autor.

        // Act: Se pide uno por un id cualquiera.
        var response = await _client.GetAsync($"{Url}/unknown", TestContext.Current.CancellationToken);

        // Assert: No existe, pero no es un error del servidor.
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
