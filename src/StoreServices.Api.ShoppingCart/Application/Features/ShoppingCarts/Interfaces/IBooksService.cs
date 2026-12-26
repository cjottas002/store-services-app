using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;

namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Interfaces;

public interface IBooksService
{
    /// <summary>Devuelve null si el libro no existe o no se puede consultar.</summary>
    Task<BookDto?> GetBookAsync(Guid bookId, CancellationToken cancellationToken);
}
