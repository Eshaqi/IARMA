
using IARMA.Application.Common.Exceptions;
using IARMA.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Application.Features.Auth;

public class SignOutCommand : IRequest<Unit>
{
    public string RefreshToken { get; set; } = default!;
}

public class SignOutCommandHandler : IRequestHandler<SignOutCommand, Unit>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IHttpRequestContext _requestContext;
    private readonly IAuthService _authService;

    public SignOutCommandHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService, IHttpRequestContext requestContext, IAuthService authService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _requestContext = requestContext;
        _authService = authService;
    }

    public async Task<Unit> Handle(SignOutCommand request, CancellationToken cancellationToken)
    {
        //Look up refresh token
        var token = await _dbContext.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.Token == request.RefreshToken, cancellationToken);

        if(token is null)
        {
            throw new NotFoundException("Refresh token not found");
        }

        // Ensure token belongs to the authenticated user
        if(_currentUserService.UserId is null || token.UserId != _currentUserService.UserId)
        {
            throw new UnauthorizedAccessException("You cannot revoke tokens that aren't yours");
        }

        ////Revoke if active (idempotent)
        //if(token.Revoked == null)
        //{
        //    token.Revoked = DateTime.UtcNow;
        //    token.RevokedByIp = _requestContext.ClientIp;
        //    await _dbContext.SaveChangesAsync(cancellationToken);
        //}

        // ❌ Instead of just revoking → Delete from DB
        _dbContext.RefreshTokens.Remove(token);
        await _dbContext.SaveChangesAsync(cancellationToken);

        //Optional: also sign out of Identity cookie if use it
        await _authService.SignOutAsync();

        return Unit.Value;
    }
}
