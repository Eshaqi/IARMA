
using AutoMapper;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.Roles.Commands.Create;

public class CreateRoleCommand : IRequest<RoleResponseDto>
{
    public string RoleName { get; set; } = default!;
}

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, RoleResponseDto>
{
    private readonly IRolesService _rolesService;
    private readonly IMapper _mapper;

    public CreateRoleCommandHandler(IRolesService rolesService, IMapper mapper)
    {
        _rolesService = rolesService;
        _mapper = mapper;
    }

    public async Task<RoleResponseDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _rolesService.CreateRoleAsync(request.RoleName);
        return _mapper.Map<RoleResponseDto>(role);
    }
}
