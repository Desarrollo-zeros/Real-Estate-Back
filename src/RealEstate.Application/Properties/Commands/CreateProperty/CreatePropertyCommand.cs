using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.CreateProperty;

public record CreatePropertyCommand(
    string Name,
    string Address,
    decimal Price,
    string CodeInternal,
    int Year,
    string IdOwner
) : IRequest<Result<string>>;
