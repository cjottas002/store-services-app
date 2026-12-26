namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Dtos;

/// <summary>Datos de un libro tal como los devuelve Book API.</summary>
public record BookDto(Guid LibraryMaterialId, string? Title, DateTime? PublicationDate, Guid? AuthorBook);
