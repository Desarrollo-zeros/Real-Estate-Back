using AutoMapper;
using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Properties.Queries.GetProperties;

public class GetPropertiesQueryHandler : IRequestHandler<GetPropertiesQuery, PagedResult<PropertyListDto>>
{
    private readonly IPropertyReadRepository _propertyRepository;
    private readonly IMapper _mapper;

    public GetPropertiesQueryHandler(IPropertyReadRepository propertyRepository, IMapper mapper)
    {
        _propertyRepository = propertyRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<PropertyListDto>> Handle(GetPropertiesQuery request, CancellationToken cancellationToken)
    {
        var pagedProperties = await _propertyRepository.GetPropertiesAsync(
            request.Name,
            request.Address,
            request.MinPrice,
            request.MaxPrice,
            request.Page,
            request.PageSize,
            request.SortBy,
            request.SortDescending,
            cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<PropertyListDto>>(pagedProperties.Items);

        return new PagedResult<PropertyListDto>(
            dtos,
            pagedProperties.Page,
            pagedProperties.PageSize,
            pagedProperties.TotalCount);
    }
}
