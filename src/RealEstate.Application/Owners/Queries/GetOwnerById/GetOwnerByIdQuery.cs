using MediatR;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Owners.Queries.GetOwnerById;

public record GetOwnerByIdQuery(string Id) : IRequest<OwnerDto?>;
