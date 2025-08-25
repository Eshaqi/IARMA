
using AutoMapper;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.AdminUser.Queries;

public class GetUserRoleQuery : IRequest<UserRolesDto>
{
    public string UserId { get; set; } = default!;
}

public class GetUserRoleQueryHandler : IRequestHandler<GetUserRoleQuery, UserRolesDto>
{
    private readonly IAdminUserService _adminUserService;
    private readonly IMapper _mapper;

    public GetUserRoleQueryHandler(IAdminUserService adminUserService, IMapper mapper)
    {
        _adminUserService = adminUserService;
        _mapper = mapper;
    }

    public async Task<UserRolesDto> Handle(GetUserRoleQuery request, CancellationToken cancellationToken)
    {
        var roles = await _adminUserService.GetUserRolesAsync(request.UserId);

        var dto = _mapper.Map<UserRolesDto>(request);
        dto.Roles = roles;

        return dto;
    }
}
