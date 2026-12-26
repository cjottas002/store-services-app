using MediatR;
using StoreServices.Api.ShoppingCart.Models;
using StoreServices.Api.ShoppingCart.Persistence;

namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Commands.CreateCart;

public class CreateCartCommandHandler(CartContext context, TimeProvider timeProvider)
    : IRequestHandler<CreateCartCommand, int>
{
    public async Task<int> Handle(CreateCartCommand command, CancellationToken cancellationToken)
    {
        var cart = new CartSession
        {
            CreationDate = command.SessionCreationDate,
            Details = CreateDetails(command.ProductList ?? [])
        };

        // El carrito y sus productos se guardan juntos: si algo falla, no queda un carrito a medias.
        context.CartSession.Add(cart);
        await context.SaveChangesAsync(cancellationToken);

        return cart.CartSessionId;
    }

    private List<CartSessionDetail> CreateDetails(List<Guid> productIds)
    {
        var creationDate = timeProvider.GetUtcNow().UtcDateTime;

        return productIds
            .Select(productId => new CartSessionDetail
            {
                CreationDate = creationDate,
                SelectedProduct = productId.ToString()
            })
            .ToList();
    }
}
