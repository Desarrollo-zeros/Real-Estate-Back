using MediatR;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Properties.Queries.GetPropertyById;

public record GetPropertyByIdQuery(string Id) : IRequest<PropertyDetailDto?>;
