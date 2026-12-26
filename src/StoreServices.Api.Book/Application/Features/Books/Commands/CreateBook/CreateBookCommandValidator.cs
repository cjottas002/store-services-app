using FluentValidation;

namespace StoreServices.Api.Book.Application.Features.Books.Commands.CreateBook;

public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
{
    public CreateBookCommandValidator()
    {
        RuleFor(command => command.Title).NotEmpty();
        RuleFor(command => command.PublicationDate).NotEmpty();
        // En un Guid?, NotEmpty solo rechaza null.
        RuleFor(command => command.AuthorBook).NotEmpty().NotEqual(Guid.Empty);
    }
}
