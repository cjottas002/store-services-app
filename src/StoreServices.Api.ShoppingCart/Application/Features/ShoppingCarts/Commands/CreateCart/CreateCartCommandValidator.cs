using FluentValidation;

namespace StoreServices.Api.ShoppingCart.Application.Features.ShoppingCarts.Commands.CreateCart;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(command => command.SessionCreationDate).NotEmpty();
        RuleFor(command => command.ProductList).NotEmpty();
        RuleForEach(command => command.ProductList).NotEmpty();
    }
}
