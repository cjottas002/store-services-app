using MediatR;
using StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;

namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Queries.GetCart;

/// <summary>Devuelve null si el carrito no existe.</summary>
public record GetCartQuery(int CartSessionId) : IRequest<CartDto?>;
