using System.Linq.Expressions;
using StoreServices.Api.Author.Application.Features.Authors.Dtos;
using StoreServices.Api.Author.Models;

namespace StoreServices.Api.Author.Application.Features.Authors.Mappers;

public static class AuthorMapper
{
    /// <summary>Se expresa como árbol para que la base de datos devuelva solo las columnas necesarias.</summary>
    public static readonly Expression<Func<AuthorBook, AuthorDto>> ToDto =
        author => new AuthorDto(author.Name, author.LastName, author.BirthDate, author.AuthorBookGuid);
}
