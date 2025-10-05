using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Users.Commands.ChangePassword;
using RealEstate.Application.Users.Commands.UpdateUserProfile;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;

namespace RealEstate.API.Controllers;

[Route("api/v1/users")]
[Authorize]
public class UserController : BaseApiController
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Update current user profile
    /// </summary>
    [HttpPut("profile")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return UnauthorizedResponse("User not authenticated");
        }

        var command = new UpdateUserProfileCommand(userId, request.Name, request.Email);
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequestResponse(result.Error ?? "Failed to update profile");
        }

        return SuccessResponse<object>(null!, "Profile updated successfully");
    }

    /// <summary>
    /// Change current user password
    /// </summary>
    [HttpPut("change-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return UnauthorizedResponse("User not authenticated");
        }

        var command = new ChangePasswordCommand(userId, request.CurrentPassword, request.NewPassword);
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequestResponse(result.Error ?? "Failed to change password");
        }

        return SuccessResponse<object>(null!, "Password changed successfully");
    }
}
[ExcludeFromCodeCoverage]
public record UpdateProfileRequest(string Name, string Email);
[ExcludeFromCodeCoverage]
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
