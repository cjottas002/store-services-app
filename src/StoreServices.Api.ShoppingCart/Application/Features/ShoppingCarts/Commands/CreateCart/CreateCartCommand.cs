using MediatR;

namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Commands.CreateCart;

public record CreateCartCommand(DateTime SessionCreationDate, List<Guid>? ProductList) : IRequest<int>;
