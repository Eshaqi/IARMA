
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace IARMA.Application.Features.Users.Commands.Update;

public class UpdateUserCommand : IRequest<UserDto>
{
    public string FirstName { get; init; } = default!;
    public string LastName { get; init; } = default!;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }

    public IFormFile? ProfileImage { get; init; }

    // Optional address fields (for profile)
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IIdentityService _identityService;

    public UpdateUserCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.UpdateUserAsync(request, cancellationToken);
        return result;
    }
}
