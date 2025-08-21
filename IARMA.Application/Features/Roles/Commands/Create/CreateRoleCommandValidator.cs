
using FluentValidation;

namespace IARMA.Application.Features.Roles.Commands.Create;

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.RoleName).NotEmpty().WithMessage("Role name is required").MaximumLength(256).WithMessage("Role name is too long");
    }
}
