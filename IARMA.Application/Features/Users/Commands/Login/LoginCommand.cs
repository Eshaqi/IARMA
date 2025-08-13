
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IARMA.Application.Features.Users.Commands.Login;

public class LoginCommand : IRequest<LoginResponseDto>
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly IJWTTokenGenerator _jwtTokenGenerator;
    private readonly ILoginService _loginService;
    private readonly UserManager<ApplicationUser> _userManager;

    public LoginCommandHandler(IJWTTokenGenerator jwtTokenGenerator, ILoginService loginService, UserManager<ApplicationUser> userManager)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _loginService = loginService;
        _userManager = userManager;
    }

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _loginService.SigningAsync(request.UserName, request.Password);

        if(!result)
        {
            throw new BadRequestException("Invalid username or password");
        }

        // Fetch the user from the database
        var user = await _userManager.FindByNameAsync(request.UserName);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }

        // Get roles
        var roles = await _userManager.GetRolesAsync(user);
        // Generate JWT Token
        var token = _jwtTokenGenerator.GenerateToken(new UserTokenDetails(user.Id, user.UserName!, roles));

        //Return the response DTO
        return new LoginResponseDto
        {
            UserId = user.Id,
            Name = request.UserName ?? user.Email ?? string.Empty,
            Token = token,
        };
    }
}
