using IARMA.Application.Common.Interfaces;
using MediatR;

namespace IARMA.Application.Features.AdminUser.Command.AssignUserRoles;

public class AssignUserRolesCommand : IRequest<int>
{
    public string UserName { get; set; } = default!;
    public IList<string> Roles { get; set; } = new List<string>();
}

public class AssignUserRolesCommandHandler : IRequestHandler<AssignUserRolesCommand, int>
{
    private readonly IAdminUserService _adminUserService;

    public AssignUserRolesCommandHandler(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    public async Task<int> Handle(AssignUserRolesCommand request, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.AssignUserToRole(request.UserName, request.Roles);
        return result ? 1 : 0;
    }
}


