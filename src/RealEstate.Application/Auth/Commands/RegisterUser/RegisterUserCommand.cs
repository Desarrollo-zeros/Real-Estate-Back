using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Auth.Commands.RegisterUser;

public record RegisterUserCommand(
    string Username,
    string Email,
    string Password,
    string Name,
    List<string> Roles
) : IRequest<Result<string>>;
