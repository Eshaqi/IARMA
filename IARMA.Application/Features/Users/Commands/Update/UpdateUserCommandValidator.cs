
using FluentValidation;

namespace IARMA.Application.Features.Users.Commands.Update;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.FirstName)
           .MaximumLength(50)
           .WithMessage("First name can't exceed 50 characters.");

        RuleFor(x => x.LastName)
            .MaximumLength(50)
            .WithMessage("Last name can't exceed 50 characters.");

        RuleFor(x => x.Address)
            .MaximumLength(100);

        RuleFor(x => x.City)
            .MaximumLength(50);

        RuleFor(x => x.Country)
            .MaximumLength(50);
    }
}
