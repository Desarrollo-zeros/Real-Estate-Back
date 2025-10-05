using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Owners.Commands;

public record CreateOwnerCommand(
    string Name,
    string Address,
    DateTime Birthday,
    string? Photo = null
) : IRequest<Result<string>>;
