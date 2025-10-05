using AutoMapper;
using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.PropertyTraces.Queries.GetAllPropertyTraces;

public class GetAllPropertyTracesQueryHandler : IRequestHandler<GetAllPropertyTracesQuery, PagedResult<PropertyTraceDto>>
{
    private readonly IPropertyTraceReadRepository _traceRepository;
    private readonly IMapper _mapper;

    public GetAllPropertyTracesQueryHandler(IPropertyTraceReadRepository traceRepository, IMapper mapper)
    {
        _traceRepository = traceRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<PropertyTraceDto>> Handle(GetAllPropertyTracesQuery request, CancellationToken cancellationToken)
    {
        var traces = await _traceRepository.GetAllAsync(request.Page, request.PageSize, cancellationToken);
        
        return new PagedResult<PropertyTraceDto>(
            _mapper.Map<IReadOnlyList<PropertyTraceDto>>(traces.Items),
            traces.Page,
            traces.PageSize,
            traces.TotalCount
        );
    }
}
