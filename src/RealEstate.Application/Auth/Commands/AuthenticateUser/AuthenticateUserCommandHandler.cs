using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Auth.Commands.AuthenticateUser;

public class AuthenticateUserCommandHandler : IRequestHandler<AuthenticateUserCommand, Result<AuthenticateUserResult>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public AuthenticateUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AuthenticateUserResult>> Handle(AuthenticateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Get user by email
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null)
                return Result.Failure<AuthenticateUserResult>("Invalid email or password");

            // Check if user is active
            if (!user.IsActive)
                return Result.Failure<AuthenticateUserResult>("User account is deactivated");

            // Verify password
            var passwordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
            if (!passwordValid)
                return Result.Failure<AuthenticateUserResult>("Invalid email or password");

            // Record login
            user.RecordLogin();
            await _userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = new AuthenticateUserResult(
                user.Id,
                user.Username,
                user.Email,
                user.Name,
                user.Roles);

            return Result.Success(result);
        }
        catch (Exception ex)
        {
            return Result.Failure<AuthenticateUserResult>($"Authentication failed: {ex.Message}");
        }
    }
}
