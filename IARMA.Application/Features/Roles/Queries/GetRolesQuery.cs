
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.Roles.Queries;

public class GetRolesQuery : IRequest<List<RoleResponseDto>>
{
}

public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, List<RoleResponseDto>>
{
    private readonly IRolesService _rolesService;

    public GetRolesQueryHandler(IRolesService rolesService)
    {
        _rolesService = rolesService;
    }

    public Task<List<RoleResponseDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = _rolesService.GetRolesAsync();
        return roles;
    }
}
