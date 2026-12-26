using MediatR;
using StoreServices.Api.Book.Application.Features.Books.Dtos;

namespace StoreServices.Api.Book.Application.Features.Books.Queries.GetBook;

/// <summary>Devuelve null si el libro no existe.</summary>
public record GetBookQuery(Guid BookId) : IRequest<BookMaterialDto?>;
