using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Properties.Commands.AddPropertyImage;
using RealEstate.Application.Properties.Commands.CreateProperty;
using RealEstate.Application.Properties.Commands.DeleteProperty;
using RealEstate.Application.Properties.Commands.RemovePropertyImage;
using RealEstate.Application.Properties.Commands.UpdateProperty;
using RealEstate.Application.Properties.Queries.GetProperties;
using RealEstate.Application.Properties.Queries.GetPropertyById;
using System.Diagnostics.CodeAnalysis;

namespace RealEstate.API.Controllers;

[Route("api/v1/[controller]")]
public class PropertiesController : BaseApiController
{
    private readonly IMediator _mediator;

    public PropertiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all properties with filtering, pagination, and sorting
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "Read")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetProperties(
        [FromQuery] string? name,
        [FromQuery] string? address,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = "Name",
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPropertiesQuery(name, address, minPrice, maxPrice, page, pageSize, sortBy, sortDescending);
        var result = await _mediator.Send(query, cancellationToken);
        return SuccessResponse(result, "Properties retrieved successfully");
    }

    /// <summary>
    /// Get property by ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetPropertyById(string id, CancellationToken cancellationToken = default)
    {
        var query = new GetPropertyByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result == null)
            return NotFoundResponse("Property not found");

        return SuccessResponse(result, "Property retrieved successfully");
    }

    /// <summary>
    /// Create a new property
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateProperty(
        [FromBody] CreatePropertyCommand command,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequestResponse(result.Error ?? "Failed to create property");

        return CreatedResponse(new { id = result.Value }, "Property created successfully");
    }

    /// <summary>
    /// Update an existing property
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateProperty(
        string id,
        [FromBody] UpdatePropertyCommand command,
        CancellationToken cancellationToken = default)
    {
        if (id != command.Id)
            return BadRequestResponse("ID mismatch");

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                return NotFoundResponse(result.Error);
            return BadRequestResponse(result.Error ?? "Failed to update property");
        }

        return SuccessResponse("Property updated successfully");
    }

    /// <summary>
    /// Delete a property (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteProperty(string id, CancellationToken cancellationToken = default)
    {
        var command = new DeletePropertyCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return HandleResult(result, "Property deleted successfully");
    }

    /// <summary>
    /// Add an image to a property
    /// </summary>
    [HttpPost("{id}/images")]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AddPropertyImage(
        string id,
        [FromBody] AddPropertyImageRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new AddPropertyImageCommand(id, request.File, request.Enabled);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsFailure)
        {
            if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                return NotFoundResponse(result.Error);
            return BadRequestResponse(result.Error ?? "Failed to add image");
        }

        return CreatedResponse(new { imageId = result.Value }, "Image added successfully");
    }

    /// <summary>
    /// Remove an image from a property
    /// </summary>
    [HttpDelete("{id}/images/{imageId}")]
    [Authorize(Policy = "Write")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RemovePropertyImage(
        string id,
        string imageId,
        CancellationToken cancellationToken = default)
    {
        var command = new RemovePropertyImageCommand(id, imageId);
        var result = await _mediator.Send(command, cancellationToken);

        return HandleResult(result, "Image removed successfully");
    }
}
[ExcludeFromCodeCoverage]
public record AddPropertyImageRequest(string File, bool Enabled = false);
