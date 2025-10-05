using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result<string>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogService _auditLogService;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        IAuditLogService auditLogService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
    }

    public async Task<Result<string>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // Check if email already exists
        var emailExists = await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken);
        if (emailExists)
            return Result.Failure<string>("Email already registered");

        // Check if username already exists
        var usernameExists = await _userRepository.ExistsByUsernameAsync(request.Username, cancellationToken);
        if (usernameExists)
            return Result.Failure<string>("Username already taken");

        try
        {
            var userId = Guid.NewGuid().ToString();
            var passwordHash = _passwordHasher.HashPassword(request.Password);

            var user = new User(
                userId,
                request.Username,
                request.Email,
                passwordHash,
                request.Name,
                request.Roles);

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditLogService.LogAsync(
                "REGISTER",
                "User",
                userId,
                userId, // Self registration
                new { request.Username, request.Email, request.Name, request.Roles },
                cancellationToken);

            return Result.Success(userId);
        }
        catch (Exception ex)
        {
            return Result.Failure<string>($"Failed to register user: {ex.Message}");
        }
    }
}
