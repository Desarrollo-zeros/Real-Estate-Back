using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Users.Commands.UpdateUserProfile;

public record UpdateUserProfileCommand(
    string UserId,
    string Name,
    string Email
) : IRequest<Result<Unit>>;
