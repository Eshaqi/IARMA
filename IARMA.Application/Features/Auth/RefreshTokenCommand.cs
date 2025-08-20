using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using IARMA.Application.DTOs;
using IARMA.Domain.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Application.Features.Auth;

public class RefreshTokenCommand : IRequest<LoginResponseDto>
{
    public string RefreshToken { get; set; } = default!;
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, LoginResponseDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IJWTTokenGenerator _jwtTokenGenerator;
    private readonly IHttpRequestContext _requestContext;
    private readonly UserManager<ApplicationUser> _userManger;

    public RefreshTokenCommandHandler(IApplicationDbContext dbContext, IJWTTokenGenerator jwtTokenGenerator, IHttpRequestContext requestContext, UserManager<ApplicationUser> userManger)
    {
        _dbContext = dbContext;
        _jwtTokenGenerator = jwtTokenGenerator;
        _requestContext = requestContext;
        _userManger = userManger;
    }

    public async Task<LoginResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
       //1) Find the refresh token in DB (it's tied to a user)
       var existing = await _dbContext.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.Token == request.RefreshToken, cancellationToken);

        if (existing is null)
        {
            throw new NotFoundException("Invalid refresh token");
        }

        //2) Validate it's active (not revoked/Expired)
        if(!existing.IsActive)
        {
            throw new UnauthorizedAccessException("Refresh token is not active");
        }
        var user = existing.User;
        var roles = await _userManger.GetRolesAsync(user);

        //3) Create a new access token
        var newAcces = _jwtTokenGenerator.GenerateToken(new UserTokenDetails(user.Id, user.UserName!, roles));

        //4) Rotate the refresh token (recommended)
        var newRefresh = _jwtTokenGenerator.GenerateRefreshToken(_requestContext.ClientIp);

        existing.Revoked = DateTime.UtcNow;
        existing.RevokedByIp = _requestContext.ClientIp;
        existing.ReplacedByToken = newRefresh.Token;

        //5) Return the new Pair (include refresh expiry)
        return new LoginResponseDto
        {
            UserId = user.Id,
            Name = user.UserName ?? user.Email ?? string.Empty,
            AccessToken = newAcces,
            RefreshToken = newRefresh.Token,
            RefreshTokenExpires = newRefresh.Expires
        };
    }
}
