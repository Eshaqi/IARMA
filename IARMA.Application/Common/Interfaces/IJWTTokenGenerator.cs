
using IARMA.Application.DTOs;

namespace IARMA.Application.Common.Interfaces;

public interface IJWTTokenGenerator
{
    string GenerateToken(UserTokenDetails userDetails);
}
