using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Owners.Commands;
using RealEstate.Application.Owners.Queries;
using RealEstate.Application.Owners.Queries.GetOwnerById;

namespace RealEstate.API.Controllers;

[Route("api/v1/[controller]")]
public class OwnersController : BaseApiController
{
    private readonly IMediator _mediator;

    public OwnersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all owners with optional filters
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "Read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetOwners(
        [FromQuery] string? name = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetOwnersQuery(name, page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);
        return SuccessResponse(result, "Owners retrieved successfully");
    }

    /// <summary>
    /// Get owner by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "Read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetOwnerById(string id, CancellationToken cancellationToken = default)
    {
        var query = new GetOwnerByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFoundResponse("Owner not found");

        return SuccessResponse(result, "Owner retrieved successfully");
    }

    /// <summary>
    /// Create a new owner
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateOwner([FromBody] CreateOwnerCommand command, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequestResponse(result.Error ?? "Failed to create owner");

        return CreatedResponse(new { id = result.Value }, "Owner created successfully");
    }

    /// <summary>
    /// Update an existing owner
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateOwner(string id, [FromBody] UpdateOwnerCommand command, CancellationToken cancellationToken = default)
    {
        if (id != command.Id)
            return BadRequestResponse("ID mismatch");

        var result = await _mediator.Send(command, cancellationToken);

        return HandleResult(result, "Owner updated successfully");
    }

    /// <summary>
    /// Delete an owner
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteOwner(string id, CancellationToken cancellationToken = default)
    {
        var command = new DeleteOwnerCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return HandleResult(result, "Owner deleted successfully");
    }
}
