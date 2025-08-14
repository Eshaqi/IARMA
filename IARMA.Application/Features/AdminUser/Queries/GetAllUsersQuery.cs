
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.AdminUser.Queries;

public record GetAllUsersQuery : IRequest<List<AdminUserDto>>
{
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<AdminUserDto>>
{
    private readonly IAdminUserService _adminUserService;

    public GetAllUsersQueryHandler(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    public async Task<List<AdminUserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _adminUserService.GetAllUsersAsync();
        return users;
    }
}
