using MediatR;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.DeleteProperty;

public record DeletePropertyCommand(string Id) : IRequest<Result>;
