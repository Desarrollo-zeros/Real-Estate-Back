using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RealEstate.Application.Auth.Commands.AuthenticateUser;
using RealEstate.Application.Auth.Commands.RegisterUser;
using RealEstate.Application.Auth.Queries.GetUserByEmail;
using RealEstate.Application.Auth.Queries.GetUserById;
using Swashbuckle.AspNetCore.Annotations;
using System.Diagnostics.CodeAnalysis;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RealEstate.API.Controllers;

[Route("api/v1/[controller]")]
public class AuthController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [SwaggerOperation(
        Summary = "Register New User",
        Description = "Creates a new user account with the provided credentials"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "User registered successfully")]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid request or user already exists")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        var command = new RegisterUserCommand(
            request.Username,
            request.Email,
            request.Password,
            request.Name,
            request.Roles);

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequestResponse(result.Error ?? "Registration failed");

        return CreatedResponse(new { userId = result.Value }, "User registered successfully");
    }

    /// <summary>
    /// Authenticate user and generate JWT token
    /// </summary>
    [HttpPost("login")]
    [SwaggerOperation(
        Summary = "User Login",
        Description = "Authenticates user credentials and returns a JWT token"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Login successful")]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "Invalid credentials")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var command = new AuthenticateUserCommand(request.Email, request.Password);
        var result = await _mediator.Send(command);

        if (!result.IsSuccess || result.Value == null)
            return UnauthorizedResponse(result.Error ?? "Invalid credentials");

        var user = result.Value;
        var token = GenerateJwtToken(user.UserId, user.Username, user.Roles);

        // Set HttpOnly cookie for secure authentication
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,  // No accesible via JavaScript - previene XSS
            Secure = !_configuration.GetValue<bool>("IsDevelopment"),  // Solo HTTPS en producción
            SameSite = SameSiteMode.Lax, // Protección CSRF
            Expires = token.ExpiresAt,
            Path = "/"
        };
        
        Response.Cookies.Append("realestate_auth_token", token.Token, cookieOptions);

        var loginResponse = new
        {
            token = token.Token,
            expiresAt = token.ExpiresAt,
            user = new
            {
                userId = user.UserId,
                username = user.Username,
                email = user.Email,
                name = user.Name,
                roles = user.Roles
            }
        };

        return SuccessResponse(loginResponse, "Login successful");
    }

    /// <summary>
    /// Logout user and clear authentication cookie
    /// </summary>
    [HttpPost("logout")]
    [SwaggerOperation(
        Summary = "User Logout",
        Description = "Clears the authentication cookie and logs out the user"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Logout successful")]
    public IActionResult Logout()
    {
        // Clear the authentication cookie
        Response.Cookies.Delete("realestate_auth_token", new CookieOptions
        {
            HttpOnly = true,
            Secure = !_configuration.GetValue<bool>("IsDevelopment"),
            SameSite = SameSiteMode.Lax,
            Path = "/"
        });

        return SuccessResponse(new { }, "Logout successful");
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{userId}")]
    [Authorize]
    [SwaggerOperation(
        Summary = "Get User By ID",
        Description = "Retrieves user information by user ID"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "User found")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "User not found")]
    public async Task<IActionResult> GetUserById(string userId)
    {
        var query = new GetUserByIdQuery(userId);
        var result = await _mediator.Send(query);

        return HandleResult(result, "User retrieved successfully");
    }

    /// <summary>
    /// Get user by email
    /// </summary>
    [HttpGet("by-email/{email}")]
    [Authorize(Roles = "Admin")]
    [SwaggerOperation(
        Summary = "Get User By Email",
        Description = "Retrieves user information by email (Admin only)"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "User found")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "User not found")]
    public async Task<IActionResult> GetUserByEmail(string email)
    {
        var query = new GetUserByEmailQuery(email);
        var result = await _mediator.Send(query);

        return HandleResult(result, "User retrieved successfully");
    }

    /// <summary>
    /// Generate a public guest token with read-only permissions (for public trace access)
    /// </summary>
    [HttpPost("token")]
    [AllowAnonymous]
    [SwaggerOperation(
        Summary = "Generate Public Guest Token",
        Description = "Creates a temporary JWT token with read-only permissions for public access to traces and properties"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Token generated successfully")]
    public IActionResult GenerateGuestToken()
    {
        // Generate token for anonymous guest with Viewer role (read-only)
        var guestId = $"guest-{Guid.NewGuid()}";
        var token = GenerateJwtToken(guestId, "Guest", new List<string> { "Viewer" });

        return Ok(new
        {
            token = token.Token,
            expiresAt = token.ExpiresAt
        });
    }

    private TokenResponse GenerateJwtToken(string userId, string username, List<string> roles)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        var key = Encoding.ASCII.GetBytes(secretKey);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, username),
            new Claim("userId", userId),
            new Claim("username", username)
        };

        // Add role claims
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpirationMinutes"] ?? "60")),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return new TokenResponse
        {
            Token = tokenString,
            ExpiresAt = tokenDescriptor.Expires!.Value
        };
    }
}

/// <summary>
/// Request model for user registration
/// </summary>
[ExcludeFromCodeCoverage]
public class RegisterUserRequest
{
    /// <example>john.doe</example>
    public string Username { get; set; } = string.Empty;

    /// <example>john.doe@example.com</example>
    public string Email { get; set; } = string.Empty;

    /// <example>SecurePass123!</example>
    public string Password { get; set; } = string.Empty;

    /// <example>John Doe</example>
    public string Name { get; set; } = string.Empty;

    /// <example>["Editor"]</example>
    public List<string> Roles { get; set; } = new();
}

/// <summary>
/// Request model for user login
/// </summary>
[ExcludeFromCodeCoverage]
public class LoginRequest
{
    /// <example>john.doe@example.com</example>
    public string Email { get; set; } = string.Empty;

    /// <example>SecurePass123!</example>
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Example model for generating JWT tokens (Deprecated).
/// </summary>
[ExcludeFromCodeCoverage]
public class TokenRequest
{
    /// <example>user-123</example>
    public string UserId { get; set; } = string.Empty;

    /// <example>john.doe</example>
    public string Username { get; set; } = string.Empty;

    /// <example>Admin</example>
    public string Role { get; set; } = string.Empty;
}

[ExcludeFromCodeCoverage]
public class TokenResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
