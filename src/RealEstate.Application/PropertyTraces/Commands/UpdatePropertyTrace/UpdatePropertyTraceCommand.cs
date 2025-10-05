using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.PropertyTraces.Commands.UpdatePropertyTrace;

public record UpdatePropertyTraceCommand(
    string Id,
    DateTime DateSale,
    string Name,
    decimal Value,
    decimal Tax
) : IRequest<Result<Unit>>;
