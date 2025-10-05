using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Owners.Commands;

public record DeleteOwnerCommand(string Id) : IRequest<Result<Unit>>;
