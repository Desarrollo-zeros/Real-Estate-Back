using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.PropertyTraces.Commands.DeletePropertyTrace;

public record DeletePropertyTraceCommand(string Id) : IRequest<Result<Unit>>;
