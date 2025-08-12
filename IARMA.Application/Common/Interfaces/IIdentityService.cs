
using IARMA.Application.DTOs;
using IARMA.Application.Features.Users.Commands;

namespace IARMA.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<UserDto> CreateUserAsync(CreateUserCommand request, CancellationToken cancellationToken = default);
    Task<bool> IsEmailUnique(string email);
}
