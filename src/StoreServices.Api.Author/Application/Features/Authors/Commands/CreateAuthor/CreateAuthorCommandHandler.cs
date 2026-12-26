using MediatR;
using StoreServices.Api.Author.Models;
using StoreServices.Api.Author.Persistence;

namespace StoreServices.Api.Author.Application.Features.Authors.Commands.CreateAuthor;

public class CreateAuthorCommandHandler(AuthorContext context) : IRequestHandler<CreateAuthorCommand, string>
{
    public async Task<string> Handle(CreateAuthorCommand command, CancellationToken cancellationToken)
    {
        var authorGuid = Guid.NewGuid().ToString();

        context.AuthorBook.Add(new AuthorBook
        {
            Name = command.Name,
            LastName = command.LastName,
            BirthDate = command.BirthDate,
            AuthorBookGuid = authorGuid
        });
        await context.SaveChangesAsync(cancellationToken);

        return authorGuid;
    }
}
