using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreServices.Api.Book.Application.Features.Books.Dtos;
using StoreServices.Api.Book.Application.Features.Books.Mappers;
using StoreServices.Api.Book.Persistence;

namespace StoreServices.Api.Book.Application.Features.Books.Queries.GetBook;

public class GetBookQueryHandler(LibraryContext context) : IRequestHandler<GetBookQuery, BookMaterialDto?>
{
    public Task<BookMaterialDto?> Handle(GetBookQuery query, CancellationToken cancellationToken)
    {
        return context.LibraryMaterial
            .Where(book => book.LibraryMaterialId == query.BookId)
            .Select(BookMaterialMapper.ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
