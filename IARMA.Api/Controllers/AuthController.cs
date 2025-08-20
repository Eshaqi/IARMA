using IARMA.Application.DTOs;
using IARMA.Application.Features.Auth;
using IARMA.Application.Features.Users.Commands.Create;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IARMA.Api.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPost("sign-in")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] SignInCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("sign-out")]
    public async Task<IActionResult> SignOut([FromBody] SignOutCommand command, CancellationToken ct)
    {
        // Body: { "refreshToken": "..." }
        await _mediator.Send(command, ct);
        return NoContent();
    }

    [Authorize]
    [HttpPost("sign-out-all")]
    public async Task<IActionResult> SignOutAll(CancellationToken ct)
    {
        await _mediator.Send(new SignOutAllCommand(), ct);
        return NoContent();
    }

}
