using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Users.Commands.ChangePassword;

public record ChangePasswordCommand(
    string UserId,
    string CurrentPassword,
    string NewPassword
) : IRequest<Result<Unit>>;
