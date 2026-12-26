using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreServices.Api.Book.Application.Features.Books.Dtos;
using StoreServices.Api.Book.Application.Features.Books.Mappers;
using StoreServices.Api.Book.Persistence;

namespace StoreServices.Api.Book.Application.Features.Books.Queries.GetBooks;

public class GetBooksQueryHandler(LibraryContext context) : IRequestHandler<GetBooksQuery, List<BookMaterialDto>>
{
    public Task<List<BookMaterialDto>> Handle(GetBooksQuery query, CancellationToken cancellationToken)
    {
        return context.LibraryMaterial.Select(BookMaterialMapper.ToDto).ToListAsync(cancellationToken);
    }
}
