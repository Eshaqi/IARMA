
using FluentValidation;

namespace IARMA.Application.Features.Roles.Commands.Update;

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty().WithMessage("Role ID is required");
        RuleFor(x => x.RoleName).NotEmpty().WithMessage("Role name is required").MaximumLength(256).WithMessage("Role name is too long");
    }
}
