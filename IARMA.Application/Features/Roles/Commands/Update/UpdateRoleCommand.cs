
using AutoMapper;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.Roles.Commands.Update;

public class UpdateRoleCommand : IRequest<RoleResponseDto>
{
    public string RoleId { get; set; } = default!;
    public string RoleName { get; set; } = default!;
}

public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, RoleResponseDto>
{
    private readonly IRolesService _rolesService;
    private readonly IMapper _mapper;

    public UpdateRoleCommandHandler(IRolesService rolesService, IMapper mapper)
    {
        _rolesService = rolesService;
        _mapper = mapper;
    }

    public async Task<RoleResponseDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var updateRole = await _rolesService.UpdateRoleAsync(request.RoleId, request.RoleName);
        return _mapper.Map<RoleResponseDto>(updateRole);
    }
}
