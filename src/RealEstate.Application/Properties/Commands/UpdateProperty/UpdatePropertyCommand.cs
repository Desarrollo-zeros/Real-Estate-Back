using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.UpdateProperty;

public record UpdatePropertyCommand(
    string Id,
    string Name,
    string Address,
    decimal Price,
    int Year
) : IRequest<Result>;
