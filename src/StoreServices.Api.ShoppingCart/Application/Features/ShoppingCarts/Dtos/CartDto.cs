namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;

public record CartDto(int CartId, DateTime? SessionCreationDate, IReadOnlyList<CartDetailDto> Products);
