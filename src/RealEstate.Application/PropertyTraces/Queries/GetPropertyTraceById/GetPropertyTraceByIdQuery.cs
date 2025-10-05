using MediatR;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.PropertyTraces.Queries.GetPropertyTraceById;

public record GetPropertyTraceByIdQuery(string Id) : IRequest<PropertyTraceDto?>;
