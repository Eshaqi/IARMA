
using AutoMapper;
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.Roles.Queries;

public class GetRoleByIdQuery : IRequest<RoleResponseDto>
{
    public string RoleId { get; set; } = default!;
}

public class GetRoleByIyIdQueryHandler : IRequestHandler<GetRoleByIdQuery, RoleResponseDto>
{
    private readonly IRolesService _rolesService;

    public GetRoleByIyIdQueryHandler(IRolesService rolesService)
    {
        _rolesService = rolesService;
    }

    public async Task<RoleResponseDto> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _rolesService.GetRoleByIdAsync(request.RoleId);
        if (role == null)
        {
            throw new NotFoundException("Role not found");
        }
        return role;
    }
}
