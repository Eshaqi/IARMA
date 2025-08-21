using IARMA.Application.DTOs;
using IARMA.Application.Features.Roles.Commands.Create;
using IARMA.Application.Features.Roles.Commands.Delete;
using IARMA.Application.Features.Roles.Commands.Update;
using IARMA.Application.Features.Roles.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IARMA.Api.Controllers;

[Route("api/")]
[ApiController]
[Authorize(Roles = "Admin")]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("roles")]
    [ProducesResponseType(typeof(RoleResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _mediator.Send(new GetRolesQuery());
        return Ok(roles);
    }

    [HttpGet("role/{id}")]
    [ProducesResponseType(typeof(RoleResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRoleById(string id)
    {
        var role = new GetRoleByIdQuery { RoleId = id };
        var roleDetails = await _mediator.Send(role);
        return Ok(roleDetails);
    }

    [HttpPost("role/create")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("role/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateRole(string id, [FromBody] UpdateRoleCommand command, CancellationToken cancellationToken)
    {
        if (id != command.RoleId)
        {
            return BadRequest("Route ID and payload Id do not match");
        }
        var updateRole = await _mediator.Send(command, cancellationToken);
        return Ok(updateRole);
    }

    [HttpDelete("role/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteRole(string id, CancellationToken cancellationToken)
    {
        var command  = new DeleteRoleCommand { RoleId = id };
        await _mediator.Send(command);
        return NoContent();
    }
}
