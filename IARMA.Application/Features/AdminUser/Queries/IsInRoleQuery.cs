
using AutoMapper;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.AdminUser.Queries;

public class IsInRoleQuery : IRequest<UserInRoleDto>
{
    public string UserId { get; set; } = default!;
    public string Role { get; set; } = default!;
}

public class IsInRoleQueryHandler : IRequestHandler<IsInRoleQuery, UserInRoleDto>
{
    private readonly IAdminUserService _adminUserService;
    private readonly IMapper _mapper;

    public IsInRoleQueryHandler(IAdminUserService adminUserService, IMapper mapper)
    {
        _adminUserService = adminUserService;
        _mapper = mapper;
    }

    public async Task<UserInRoleDto> Handle(IsInRoleQuery request, CancellationToken cancellationToken)
    {
        var isInRole = await _adminUserService.IsInRoleAsync(request.UserId, request.Role);

        var dto = _mapper.Map<UserInRoleDto>(request);
        dto.IsInRole = isInRole;

        return dto;
    }
}
