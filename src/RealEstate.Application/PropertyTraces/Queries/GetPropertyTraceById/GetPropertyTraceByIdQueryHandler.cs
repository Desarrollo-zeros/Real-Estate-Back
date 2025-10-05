using AutoMapper;
using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.PropertyTraces.Queries.GetPropertyTraceById;

public class GetPropertyTraceByIdQueryHandler : IRequestHandler<GetPropertyTraceByIdQuery, PropertyTraceDto?>
{
    private readonly IPropertyTraceReadRepository _traceRepository;
    private readonly IMapper _mapper;

    public GetPropertyTraceByIdQueryHandler(IPropertyTraceReadRepository traceRepository, IMapper mapper)
    {
        _traceRepository = traceRepository;
        _mapper = mapper;
    }

    public async Task<PropertyTraceDto?> Handle(GetPropertyTraceByIdQuery request, CancellationToken cancellationToken)
    {
        var trace = await _traceRepository.GetByIdAsync(request.Id, cancellationToken);
        return trace == null ? null : _mapper.Map<PropertyTraceDto>(trace);
    }
}
