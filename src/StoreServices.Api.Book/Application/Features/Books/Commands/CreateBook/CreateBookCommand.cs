using MediatR;

namespace StoreServices.Api.Book.Application.Features.Books.Commands.CreateBook;

public record CreateBookCommand(string? Title, DateTime? PublicationDate, Guid? AuthorBook) : IRequest<Guid>;
