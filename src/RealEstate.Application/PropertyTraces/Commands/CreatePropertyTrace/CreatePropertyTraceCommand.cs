using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.PropertyTraces.Commands.CreatePropertyTrace;

public record CreatePropertyTraceCommand(
    string IdProperty,
    DateTime DateSale,
    string Name,
    decimal Value,
    decimal Tax
) : IRequest<Result<string>>;
