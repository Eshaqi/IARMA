
using IARMA.Application.Common.Interfaces;
using MediatR;

namespace IARMA.Application.Features.AdminUser.Command.UpdateUserRoles;

public class UpdateUserRolesCommand : IRequest<int>
{
    public string UserName { get; set; } = default!;
    public IList<string> Roles { get; set; } = new List<string>();
}

public class UpdateUserRolesCommandHandler : IRequestHandler<UpdateUserRolesCommand, int>
{
    private readonly IAdminUserService _adminUserService;

    public UpdateUserRolesCommandHandler(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    public async Task<int> Handle(UpdateUserRolesCommand request, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.UpdateUserRoles(request.UserName, request.Roles);
        return result ? 1 : 0;
    }
}
