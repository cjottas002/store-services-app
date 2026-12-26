using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreServices.Api.Author.Application.Features.Authors.Dtos;
using StoreServices.Api.Author.Application.Features.Authors.Mappers;
using StoreServices.Api.Author.Persistence;

namespace StoreServices.Api.Author.Application.Features.Authors.Queries.GetAuthors;

public class GetAuthorsQueryHandler(AuthorContext context) : IRequestHandler<GetAuthorsQuery, List<AuthorDto>>
{
    public Task<List<AuthorDto>> Handle(GetAuthorsQuery query, CancellationToken cancellationToken)
    {
        return context.AuthorBook.Select(AuthorMapper.ToDto).ToListAsync(cancellationToken);
    }
}
