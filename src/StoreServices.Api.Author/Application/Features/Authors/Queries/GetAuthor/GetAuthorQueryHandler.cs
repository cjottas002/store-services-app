using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreServices.Api.Author.Application.Features.Authors.Dtos;
using StoreServices.Api.Author.Application.Features.Authors.Mappers;
using StoreServices.Api.Author.Persistence;

namespace StoreServices.Api.Author.Application.Features.Authors.Queries.GetAuthor;

public class GetAuthorQueryHandler(AuthorContext context) : IRequestHandler<GetAuthorQuery, AuthorDto?>
{
    public Task<AuthorDto?> Handle(GetAuthorQuery query, CancellationToken cancellationToken)
    {
        return context.AuthorBook
            .Where(author => author.AuthorBookGuid == query.AuthorGuid)
            .Select(AuthorMapper.ToDto)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
