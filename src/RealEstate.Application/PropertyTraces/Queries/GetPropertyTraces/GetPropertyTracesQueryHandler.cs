using AutoMapper;
using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.PropertyTraces.Queries.GetPropertyTraces;

public class GetPropertyTracesQueryHandler : IRequestHandler<GetPropertyTracesQuery, IReadOnlyList<PropertyTraceDto>>
{
    private readonly IPropertyTraceReadRepository _traceRepository;
    private readonly IMapper _mapper;

    public GetPropertyTracesQueryHandler(IPropertyTraceReadRepository traceRepository, IMapper mapper)
    {
        _traceRepository = traceRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PropertyTraceDto>> Handle(GetPropertyTracesQuery request, CancellationToken cancellationToken)
    {
        var traces = await _traceRepository.GetByIdListAsync(request.Id, cancellationToken);
        return _mapper.Map<IReadOnlyList<PropertyTraceDto>>(traces);
    }
}
