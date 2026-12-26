using System.Net;
using System.Text.Json;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Interfaces;

namespace StoreServices.Api.ShoppingCart.RemoteServices;

public class BooksService(HttpClient httpClient, ILogger<BooksService> logger) : IBooksService
{
    public async Task<BookDto?> GetBookAsync(Guid bookId, CancellationToken cancellationToken)
    {
        try
        {
            return await RequestBookAsync(bookId, cancellationToken);
        }
        catch (Exception exception) when (IsBookApiFailure(exception, cancellationToken))
        {
            logger.LogError(exception, "Could not get the book {BookId} from Book API", bookId);
            return null;
        }
    }

    private async Task<BookDto?> RequestBookAsync(Guid bookId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"api/BookMaterial/{bookId}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BookDto>(cancellationToken);
    }

    private static bool IsBookApiFailure(Exception exception, CancellationToken cancellationToken)
    {
        // Una cancelación puede ser el tiempo de espera agotado o que el cliente ha abandonado la petición.
        return exception is HttpRequestException or JsonException
               || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested);
    }
}
