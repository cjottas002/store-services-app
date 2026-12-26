namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;

/// <param name="IsAvailable">Es false si el libro ya no existe o Book API no responde. En ese caso solo se conoce su id.</param>
public record CartDetailDto(
    Guid BookId, string? BookTitle, Guid? AuthorBook, DateTime? PublicationDate, bool IsAvailable);
