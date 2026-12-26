using System.Linq.Expressions;
using StoreServices.Api.Book.Application.Features.Books.Dtos;
using StoreServices.Api.Book.Models;

namespace StoreServices.Api.Book.Application.Features.Books.Mappers;

public static class BookMaterialMapper
{
    /// <summary>Se expresa como árbol para que la base de datos devuelva solo las columnas necesarias.</summary>
    public static readonly Expression<Func<LibraryMaterial, BookMaterialDto>> ToDto =
        book => new BookMaterialDto(book.LibraryMaterialId, book.Title, book.PublicationDate, book.AuthorBook);
}
