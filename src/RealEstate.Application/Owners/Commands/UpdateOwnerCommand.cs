using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Owners.Commands;

public record UpdateOwnerCommand(
    string Id,
    string Name,
    string Address,
    DateTime Birthday,
    string? Photo = null
) : IRequest<Result<Unit>>;
