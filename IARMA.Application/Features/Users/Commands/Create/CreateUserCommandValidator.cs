
using FluentValidation;

namespace IARMA.Application.Features.Users.Commands.Create;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(u => u.FirstName).NotEmpty().WithMessage("First name is required");
        RuleFor(u => u.LastName).NotEmpty().WithMessage("Last name is required");
        RuleFor(u => u.Email).NotEmpty().WithMessage("Email is required").EmailAddress().WithMessage("Please insert a valid email");
        RuleFor(u => u.Password).NotEmpty().WithMessage("Password is required").MinimumLength(8).WithMessage("Minimum character for password is 8");
    }
}
