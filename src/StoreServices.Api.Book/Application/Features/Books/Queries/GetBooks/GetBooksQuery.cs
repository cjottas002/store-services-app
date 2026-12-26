using MediatR;
using StoreServices.Api.Book.Application.Features.Books.Dtos;

namespace StoreServices.Api.Book.Application.Features.Books.Queries.GetBooks;

public record GetBooksQuery : IRequest<List<BookMaterialDto>>;
