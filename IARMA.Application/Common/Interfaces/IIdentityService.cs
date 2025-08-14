
using IARMA.Application.DTOs;
using IARMA.Application.Features.Users.Commands.Create;
using IARMA.Application.Features.Users.Commands.Update;
using IARMA.Domain.Identity;

namespace IARMA.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<UserDto> CreateUserAsync(CreateUserCommand request, CancellationToken cancellationToken = default);
    Task<UserDto> UpdateUserAsync(UpdateUserCommand request, CancellationToken cancellationToken = default);
    Task<UserDto> GetUserDetailsAsync();
    Task<string> GetUserIdAsync(string userName);
    Task<bool> DeleteUserAsync();
    Task HandleEmailChangeAsync(ApplicationUser user, string newEmail);
    Task<bool> IsEmailUnique(string email);
    Task<bool> IsUniqueUserName(string userName);
}
