using FluentValidation;

namespace StoreServices.Api.Author.Application.Features.Authors.Commands.CreateAuthor;

public class CreateAuthorCommandValidator : AbstractValidator<CreateAuthorCommand>
{
    public CreateAuthorCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty();
        RuleFor(command => command.LastName).NotEmpty();
    }
}
