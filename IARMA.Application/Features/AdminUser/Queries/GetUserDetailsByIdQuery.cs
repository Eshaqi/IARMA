
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.AdminUser.Queries;

public class GetUserDetailsByIdQuery : IRequest<AdminUserDto>
{
    public string UserId { get; set; } = default!;
}

public class GetUserDetailsByIdQueryHandler : IRequestHandler<GetUserDetailsByIdQuery, AdminUserDto>
{
    private readonly IAdminUserService _adminUserService;
    private readonly IHelperService _helperService;

    public GetUserDetailsByIdQueryHandler(IAdminUserService adminUserService, IHelperService helperService)
    {
        _adminUserService = adminUserService;
        _helperService = helperService;
    }

    public async Task<AdminUserDto> Handle(GetUserDetailsByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.GetUserDetailsByIdAsync(await _helperService.GetUserIdAsync(request.UserId));
        return result;
    }
}
