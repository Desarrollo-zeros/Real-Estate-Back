using MediatR;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Owners.Queries;

public record GetOwnersQuery(
    string? Name = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<OwnerDto>>;
