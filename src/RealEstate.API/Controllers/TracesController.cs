using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.PropertyTraces.Queries.GetAllPropertyTraces;
using RealEstate.Application.PropertyTraces.Queries.GetPropertyTraceById;

namespace RealEstate.API.Controllers;

[Route("api/v1/traces")]
public class TracesController : BaseApiController
{
    private readonly IMediator _mediator;

    public TracesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all property traces with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "Read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllTraces(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllPropertyTracesQuery(page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);
        return SuccessResponse(result, "Property traces retrieved successfully");
    }

    /// <summary>
    /// Get a property trace by ID (Public endpoint for QR code access)
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "Read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTraceById(string id, CancellationToken cancellationToken = default)
    {
        var query = new GetPropertyTraceByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFoundResponse("Property trace not found");

        return SuccessResponse(result, "Property trace retrieved successfully");
    }
}
