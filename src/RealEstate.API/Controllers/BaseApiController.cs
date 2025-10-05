using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.Common.Models;
using System.Diagnostics.CodeAnalysis;

namespace RealEstate.API.Controllers;

/// <summary>
/// Base controller with standardized response helpers
/// </summary>
[ApiController]
[Produces("application/json")]
[ExcludeFromCodeCoverage]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Returns a success response with data
    /// </summary>
    protected IActionResult SuccessResponse<T>(T data, string message = "Operation completed successfully")
    {
        return Ok(ApiResponse<T>.SuccessResponse(data, message));
    }

    /// <summary>
    /// Returns a success response without data
    /// </summary>
    protected IActionResult SuccessResponse(string message = "Operation completed successfully")
    {
        return Ok(ApiResponse.SuccessResponse(message));
    }

    /// <summary>
    /// Returns a created response (201)
    /// </summary>
    protected IActionResult CreatedResponse<T>(T data, string message = "Resource created successfully", string? location = null)
    {
        var response = ApiResponse<T>.SuccessResponse(data, message);
        
        if (location != null)
            return Created(location, response);
        
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>
    /// Returns a bad request response (400)
    /// </summary>
    protected IActionResult BadRequestResponse(string message, object? errors = null)
    {
        return BadRequest(ApiResponse<object>.ErrorResponse(message, errors));
    }

    /// <summary>
    /// Returns a not found response (404)
    /// </summary>
    protected IActionResult NotFoundResponse(string message = "Resource not found")
    {
        return NotFound(ApiResponse<object>.ErrorResponse(message));
    }

    /// <summary>
    /// Returns an unauthorized response (401)
    /// </summary>
    protected IActionResult UnauthorizedResponse(string message = "Unauthorized access")
    {
        return Unauthorized(ApiResponse<object>.ErrorResponse(message));
    }

    /// <summary>
    /// Returns a forbidden response (403)
    /// </summary>
    protected IActionResult ForbiddenResponse(string message = "Access forbidden")
    {
        return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<object>.ErrorResponse(message));
    }

    /// <summary>
    /// Returns a no content response (204) - typically for DELETE/UPDATE operations
    /// </summary>
    protected new IActionResult NoContent()
    {
        return base.NoContent();
    }

    /// <summary>
    /// Helper to handle Result pattern and return appropriate response
    /// </summary>
    protected IActionResult HandleResult<T>(Result<T> result, string successMessage = "Operation completed successfully")
    {
        if (result.IsSuccess)
        {
            return SuccessResponse(result.Value, successMessage);
        }

        // Determine appropriate status code based on error message
        if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
            return NotFoundResponse(result.Error);

        if (result.Error?.Contains("unauthorized", StringComparison.OrdinalIgnoreCase) == true)
            return UnauthorizedResponse(result.Error);

        return BadRequestResponse(result.Error ?? "An error occurred");
    }

    /// <summary>
    /// Helper for Result without data
    /// </summary>
    protected IActionResult HandleResult(Result result, string successMessage = "Operation completed successfully")
    {
        if (result.IsSuccess)
            return SuccessResponse(successMessage);

        if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
            return NotFoundResponse(result.Error);

        if (result.Error?.Contains("unauthorized", StringComparison.OrdinalIgnoreCase) == true)
            return UnauthorizedResponse(result.Error);

        return BadRequestResponse(result.Error ?? "An error occurred");
    }
}
