using MediatR;
using StoreServices.Api.Author.Application.Features.Authors.Dtos;

namespace StoreServices.Api.Author.Application.Features.Authors.Queries.GetAuthor;

/// <summary>Devuelve null si el autor no existe.</summary>
public record GetAuthorQuery(string AuthorGuid) : IRequest<AuthorDto?>;
