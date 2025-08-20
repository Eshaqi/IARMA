
using IARMA.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace IARMA.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    public DbSet<RefreshToken> RefreshTokens { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
