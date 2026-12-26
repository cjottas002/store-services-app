using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Commands.CreateCart;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Queries.GetCart;
using StoreServices.Shared.Dtos;

namespace StoreServices.Api.ShoppingCart.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShoppingCartController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedDto<int>>> Create(
        CreateCartCommand command, CancellationToken cancellationToken)
    {
        var cartId = await mediator.Send(command, cancellationToken);

        // Sin cabecera Location: apuntaría a la dirección interna al llegar a través del gateway.
        return Created((string?)null, new CreatedDto<int>(cartId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CartDto>> GetCart(int id, CancellationToken cancellationToken)
    {
        var cart = await mediator.Send(new GetCartQuery(id), cancellationToken);
        if (cart is null) return NotFound();

        return cart;
    }
}
