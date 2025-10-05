using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Users.Commands.UpdateUserProfile;

public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand, Result<Unit>>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserProfileHandler(IUserRepository userRepository, IUnitOfWork unitOfWork  )
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;

    }

    public async Task<Result<Unit>> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        // Get user
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return Result.Failure<Unit>("User not found");
        }

        // Check if email is already taken by another user
        var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null && existingUser.Id != request.UserId)
        {
            return Result.Failure<Unit>("Email is already in use");
        }

        // Update profile
        user.UpdateProfile(request.Name, request.Email);

        // Save changes
        await _userRepository.UpdateAsync(user, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
