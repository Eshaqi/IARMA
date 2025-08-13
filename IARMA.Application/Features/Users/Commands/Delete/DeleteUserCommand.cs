
using IARMA.Application.Common.Interfaces;
using MediatR;

namespace IARMA.Application.Features.Users.Commands.Delete;

public class DeleteUserCommand : IRequest<bool>
{
}

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IIdentityService _identityService;

    public DeleteUserCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        return await _identityService.DeleteUserAsync();
        
    }
}
