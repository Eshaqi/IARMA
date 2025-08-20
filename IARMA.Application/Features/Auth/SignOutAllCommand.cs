
using IARMA.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Application.Features.Auth;

public class SignOutAllCommand : IRequest<Unit>
{
}

public class SignOutAllCommandHandler : IRequestHandler<SignOutAllCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IHttpRequestContext _requestContext;
    private readonly IAuthService _authService;

    public SignOutAllCommandHandler(
        IApplicationDbContext db,
        ICurrentUserService currentUser,
        IHttpRequestContext requestContext,
        IAuthService authService)
    {
        _db = db;
        _currentUser = currentUser;
        _requestContext = requestContext;
        _authService = authService;
    }

    public async Task<Unit> Handle(SignOutAllCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
            throw new UnauthorizedAccessException();

        var tokens = await _db.RefreshTokens
            .Where(t => t.UserId == _currentUser.UserId && t.Revoked == null)
            .ToListAsync(cancellationToken);

        if (tokens.Count > 0)
        {
            var now = DateTime.UtcNow;
            var ip = _requestContext.ClientIp;

            foreach (var t in tokens)
            {
                t.Revoked = now;
                t.RevokedByIp = ip;
            }

            await _db.SaveChangesAsync(cancellationToken);
        }

        await _authService.SignOutAsync();
        return Unit.Value;
    }
}
