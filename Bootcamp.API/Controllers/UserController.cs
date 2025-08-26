using Bootcamp.Application.User.Commands;
using Bootcamp.Application.User.Queries;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using System.Security.Claims;

namespace Bootcamp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
    public class UserController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        /// <summary>
        /// Gets user information from the JWT token claims.
        /// </summary>
        /// <returns></returns>
        [HttpGet("get-login-info")]
        public IActionResult GetLoginInfo()
        {
            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            var userName = User.FindFirst("name")?.Value ?? User.FindFirst(ClaimTypes.Name)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value;

            return Ok(new
            {
                Message = $"Hello {userName}!",
                UserId = userId,
                Email = email,
                Claims = claims
            });
        }


        /// <summary>
        /// Retrieves a list of users based on the specified query parameters.
        /// </summary>
        /// <param name="query">The query parameters used to filter and retrieve the users. Must not be null.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of users that match the query parameters. Returns a
        /// status code of 200 (OK) if the operation is successful.</returns>
        [HttpGet("get-all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllUserAsync([FromQuery] GetAllUserQuery query, CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(query, cancellationToken);

            return Ok(result);
        }

        /// <summary>
        /// Handles the bulk creation of user accounts based on the provided command.
        /// </summary>
        /// <param name="command">The command containing the list of user models to be created.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation. Returns a 200 OK response if the
        /// operation succeeds, or a 400 Bad Request response if the input is invalid.</returns>
        [HttpPost("bulk-create")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> BulkCreateUserAsync([FromBody] BulkCreateUserCommand command, CancellationToken cancellationToken = default)
        {
            if (command == null || command.UserModels == null || command.UserModels.Count == 0)
            {
                return BadRequest("UserModels list cannot be empty.");
            }

            await _mediator.Send(command, cancellationToken);

            return Ok("Bulk created successfully.");
        }
    }
}
