using IARMA.Application.DTOs;
using IARMA.Application.Features.AdminUser.Command.AssignUserRoles;
using IARMA.Application.Features.AdminUser.Command.UpdateUserRoles;
using IARMA.Application.Features.AdminUser.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IARMA.Api.Controllers
{
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("all-users")]
        [ProducesDefaultResponseType(typeof(List<AdminUserDto>))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await _mediator.Send(new GetAllUsersQuery()));
        }

        [HttpGet("user-details")]
        [ProducesDefaultResponseType(typeof(List<AdminUserDto>))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserDetails(string userId)
        {
            var result = await _mediator.Send(new GetUserDetailsByIdQuery() { UserId = userId });
            return Ok(result);
        }

        [HttpPost("assign-roles")]
        [ProducesDefaultResponseType(typeof(int))]
        public async Task<IActionResult> AssignRoles(AssignUserRolesCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("update-user-roles")]
        [ProducesDefaultResponseType(typeof(int))]
        public async Task<IActionResult> UpdateUserRoles(UpdateUserRolesCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("{userId}/roles")]
        [ProducesResponseType(typeof(UserRolesDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUserRoles(string userId)
        {
            var result = await _mediator.Send(new GetUserRoleQuery { UserId = userId });
            return Ok(result);
        }

        [HttpGet("{userId}/is-in-role/{role}")]
        [ProducesResponseType(typeof(UserInRoleDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> IsInRole(string userId, string role)
        {
            var result = await _mediator.Send(new IsInRoleQuery { UserId = userId, Role = role });
            return Ok(result);
        }
    }
}
