using MediatR;
using StoreServices.Api.Author.Application.Features.Authors.Dtos;

namespace StoreServices.Api.Author.Application.Features.Authors.Queries.GetAuthors;

public record GetAuthorsQuery : IRequest<List<AuthorDto>>;
