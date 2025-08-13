using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace IARMA.Application.Features.Users.Commands.Create;

public class CreateUserCommand : IRequest<UserDto>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string? UserName { get; set; }
    public string Password { get; set; } = default!;
    public IFormFile? ProfileImage { get; set; } 

    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

}

public class CreateCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IIdentityService _identityService;

    public CreateCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _identityService.CreateUserAsync(request, cancellationToken);
        return result;
    }
}
