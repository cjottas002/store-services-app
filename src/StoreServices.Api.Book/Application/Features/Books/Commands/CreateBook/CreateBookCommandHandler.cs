using MediatR;
using StoreServices.Api.Book.Models;
using StoreServices.Api.Book.Persistence;

namespace StoreServices.Api.Book.Application.Features.Books.Commands.CreateBook;

public class CreateBookCommandHandler(LibraryContext context) : IRequestHandler<CreateBookCommand, Guid>
{
    public async Task<Guid> Handle(CreateBookCommand command, CancellationToken cancellationToken)
    {
        var book = new LibraryMaterial
        {
            Title = command.Title,
            PublicationDate = command.PublicationDate,
            AuthorBook = command.AuthorBook
        };

        context.LibraryMaterial.Add(book);
        await context.SaveChangesAsync(cancellationToken);

        return book.LibraryMaterialId;
    }
}
