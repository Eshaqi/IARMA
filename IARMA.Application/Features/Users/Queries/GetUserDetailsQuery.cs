
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;

namespace IARMA.Application.Features.Users.Queries;

public class GetUserDetailsQuery : IRequest<UserDto>
{
}

public class GetUserDetailsQueryHandler : IRequestHandler<GetUserDetailsQuery, UserDto>
{
    private readonly IIdentityService _identityService;

    public GetUserDetailsQueryHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<UserDto> Handle(GetUserDetailsQuery request, CancellationToken cancellationToken)
    {
        return await _identityService.GetUserDetailsAsync();
        
    }
}
