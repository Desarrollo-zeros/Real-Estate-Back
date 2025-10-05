using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.PropertyTraces.Commands.CreatePropertyTrace;
using RealEstate.Application.PropertyTraces.Commands.DeletePropertyTrace;
using RealEstate.Application.PropertyTraces.Commands.UpdatePropertyTrace;
using RealEstate.Application.PropertyTraces.Queries.GetPropertyTraceById;
using RealEstate.Application.PropertyTraces.Queries.GetPropertyTraces;
using System.Diagnostics.CodeAnalysis;

namespace RealEstate.API.Controllers;

[Route("api/v1/properties/{propertyId}/traces")]
public class PropertyTracesController : BaseApiController
{
    private readonly IMediator _mediator;

    public PropertyTracesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all traces for a property
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "Read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPropertyTraces(string propertyId, CancellationToken cancellationToken = default)
    {
        var query = new GetPropertyTracesQuery(propertyId);
        var result = await _mediator.Send(query, cancellationToken);
        return SuccessResponse(result, "Property traces retrieved successfully");
    }

    /// <summary>
    /// Get a property trace by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "Read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPropertyTraceById(string propertyId, string id, CancellationToken cancellationToken = default)
    {
        var query = new GetPropertyTraceByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFoundResponse("Property trace not found");

        return SuccessResponse(result, "Property trace retrieved successfully");
    }

    /// <summary>
    /// Create a new property trace
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreatePropertyTrace(
        string propertyId,
        [FromBody] CreatePropertyTraceRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreatePropertyTraceCommand(
            propertyId,
            request.DateSale,
            request.Name,
            request.Value,
            request.Tax
        );

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                return NotFoundResponse(result.Error);
            return BadRequestResponse(result.Error ?? "Failed to create property trace");
        }

        return CreatedResponse(new { id = result.Value }, "Property trace created successfully");
    }

    /// <summary>
    /// Update an existing property trace
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdatePropertyTrace(
        string propertyId,
        string id,
        [FromBody] UpdatePropertyTraceRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdatePropertyTraceCommand(
            id,
            request.DateSale,
            request.Name,
            request.Value,
            request.Tax
        );

        var result = await _mediator.Send(command, cancellationToken);

        return HandleResult(result, "Property trace updated successfully");
    }

    /// <summary>
    /// Delete a property trace (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeletePropertyTrace(string propertyId, string id, CancellationToken cancellationToken = default)
    {
        var command = new DeletePropertyTraceCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return HandleResult(result, "Property trace deleted successfully");
    }
}
[ExcludeFromCodeCoverage]
public record CreatePropertyTraceRequest(
    DateTime DateSale,
    string Name,
    decimal Value,
    decimal Tax
);
[ExcludeFromCodeCoverage]
public record UpdatePropertyTraceRequest(
    DateTime DateSale,
    string Name,
    decimal Value,
    decimal Tax
);
