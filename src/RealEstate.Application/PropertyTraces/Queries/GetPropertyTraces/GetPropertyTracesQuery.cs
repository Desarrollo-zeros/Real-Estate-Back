using MediatR;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.PropertyTraces.Queries.GetPropertyTraces;

public record GetPropertyTracesQuery(string Id) : IRequest<IReadOnlyList<PropertyTraceDto>>;
