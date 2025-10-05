using MediatR;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.PropertyTraces.Queries.GetAllPropertyTraces;

public record GetAllPropertyTracesQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<PropertyTraceDto>>;
