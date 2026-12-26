namespace StoreServices.Api.Book.Application.Features.Books.Dtos;

public record BookMaterialDto(Guid LibraryMaterialId, string? Title, DateTime? PublicationDate, Guid? AuthorBook);
