
using AutoMapper;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.AdminUser.Command.UpdateUserRoles;

public class UpdateUserRolesCommand : IRequest<UserRoleOperationResultDto>
{
    public string UserName { get; set; } = default!;
    public IList<string> Roles { get; set; } = new List<string>();
}

public class UpdateUserRolesCommandHandler : IRequestHandler<UpdateUserRolesCommand, UserRoleOperationResultDto>
{
    private readonly IAdminUserService _adminUserService;
    private readonly IMapper _mapper;

    public UpdateUserRolesCommandHandler(IAdminUserService adminUserService, IMapper mapper)
    {
        _adminUserService = adminUserService;
        _mapper = mapper;
    }

    public async Task<UserRoleOperationResultDto> Handle(UpdateUserRolesCommand request, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.UpdateUserRoles(request.UserName, request.Roles);
    
        var dto = _mapper.Map<UserRoleOperationResultDto>(request);
        dto.Success = result;
        return dto;
    }
}
