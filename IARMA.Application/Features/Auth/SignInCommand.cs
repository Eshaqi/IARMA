using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace IARMA.Application.Features.Auth;

public class SignInCommand : IRequest<LoginResponseDto>
{
    public string UserName { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public class SignInCommandHandler : IRequestHandler<SignInCommand, LoginResponseDto>
{
    private readonly IJWTTokenGenerator _jwtTokenGenerator;
    private readonly IAuthService _authService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IApplicationDbContext _dbContext;
    private readonly IHttpRequestContext _requestContext;

    public SignInCommandHandler(IJWTTokenGenerator jwtTokenGenerator, IAuthService authService, UserManager<ApplicationUser> userManager, IApplicationDbContext dbContext, IHttpRequestContext requestContext)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _authService = authService;
        _userManager = userManager;
        _dbContext = dbContext;
        _requestContext = requestContext;
    }

    public async Task<LoginResponseDto> Handle(SignInCommand request, CancellationToken cancellationToken)
    {
        var result = await _authService.SigningAsync(request.UserName, request.Password);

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
        var accessToken = _jwtTokenGenerator.GenerateToken(new UserTokenDetails(user.Id, user.UserName!, roles));

        // Generate Refresh Token
        var refreshToken = _jwtTokenGenerator.GenerateRefreshToken(_requestContext.ClientIp);
        //TODOL pass real client IP from Controller

        user.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        //Return the response DTO
        return new LoginResponseDto
        {
            UserId = user.Id,
            Name = request.UserName ?? user.Email ?? string.Empty,
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
        };
    }

}
