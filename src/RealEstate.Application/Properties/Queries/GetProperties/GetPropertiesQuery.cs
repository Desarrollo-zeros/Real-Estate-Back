using MediatR;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Properties.Queries.GetProperties;

public record GetPropertiesQuery(
    string? Name,
    string? Address,
    decimal? MinPrice,
    decimal? MaxPrice,
    int Page = 1,
    int PageSize = 10,
    string? SortBy = "Name",
    bool SortDescending = false
) : IRequest<PagedResult<PropertyListDto>>;
