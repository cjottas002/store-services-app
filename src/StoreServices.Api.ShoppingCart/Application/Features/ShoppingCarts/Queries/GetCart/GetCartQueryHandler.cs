using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Interfaces;
using StoreServices.Api.ShoppingCart.Models;
using StoreServices.Api.ShoppingCart.Persistence;

namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Queries.GetCart;

public class GetCartQueryHandler(CartContext context, IBooksService booksService)
    : IRequestHandler<GetCartQuery, CartDto?>
{
    public async Task<CartDto?> Handle(GetCartQuery query, CancellationToken cancellationToken)
    {
        var cart = await FindCartAsync(query.CartSessionId, cancellationToken);
        if (cart is null) return null;

        var products = await GetProductsAsync(cart, cancellationToken);

        return new CartDto(cart.CartSessionId, cart.CreationDate, products);
    }

    private Task<CartSession?> FindCartAsync(int cartSessionId, CancellationToken cancellationToken)
    {
        return context.CartSession
            .AsNoTracking()
            .Include(cart => cart.Details)
            .FirstOrDefaultAsync(cart => cart.CartSessionId == cartSessionId, cancellationToken);
    }

    private Task<CartDetailDto[]> GetProductsAsync(CartSession cart, CancellationToken cancellationToken)
    {
        var details = cart.Details ?? [];

        return Task.WhenAll(details
            .OrderBy(detail => detail.CartSessionDetailId)
            .Select(detail => GetProductAsync(detail, cancellationToken)));
    }

    private async Task<CartDetailDto> GetProductAsync(CartSessionDetail detail, CancellationToken cancellationToken)
    {
        var bookId = Guid.Parse(detail.SelectedProduct!);
        var book = await booksService.GetBookAsync(bookId, cancellationToken);

        return new CartDetailDto(
            bookId, book?.Title, book?.AuthorBook, book?.PublicationDate, IsAvailable: book is not null);
    }
}
