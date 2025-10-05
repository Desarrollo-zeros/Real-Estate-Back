using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Auth.Commands.AuthenticateUser;

public record AuthenticateUserCommand(
    string Email,
    string Password
) : IRequest<Result<AuthenticateUserResult>>;

public record AuthenticateUserResult(
    string UserId,
    string Username,
    string Email,
    string Name,
    List<string> Roles
);
