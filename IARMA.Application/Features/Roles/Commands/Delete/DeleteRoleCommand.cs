
using IARMA.Application.Common.Interfaces;
using MediatR;

namespace IARMA.Application.Features.Roles.Commands.Delete;

public class DeleteRoleCommand : IRequest<Unit>
{
    public string RoleId { get; set; } = default!;
}

public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, Unit>
{
    private readonly IRolesService _rolesService;

    public DeleteRoleCommandHandler(IRolesService rolesService)
    {
        _rolesService = rolesService;
    }

    public async Task<Unit> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        await _rolesService.DeleteRoleAsync(request.RoleId);
        return Unit.Value;
    }
}
