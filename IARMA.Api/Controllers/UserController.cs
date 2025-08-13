using IARMA.Application.Features.Users.Commands.Create;
using IARMA.Application.Features.Users.Commands.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IARMA.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("sign-up")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromForm] CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPut("edit")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromForm] UpdateUserCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
