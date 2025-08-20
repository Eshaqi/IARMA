
using IARMA.Application.DTOs;
using IARMA.Domain.Entity;

namespace IARMA.Application.Common.Interfaces;

public interface IJWTTokenGenerator
{
    string GenerateToken(UserTokenDetails userDetails);
    RefreshToken GenerateRefreshToken(string ipAddress);
}
