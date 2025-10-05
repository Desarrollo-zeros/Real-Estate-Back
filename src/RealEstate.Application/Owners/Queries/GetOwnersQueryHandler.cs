using AutoMapper;
using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Owners.Queries;

public class GetOwnersQueryHandler : IRequestHandler<GetOwnersQuery, PagedResult<OwnerDto>>
{
    private readonly IOwnerReadRepository _repository;
    private readonly IMapper _mapper;

    public GetOwnersQueryHandler(IOwnerReadRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<OwnerDto>> Handle(GetOwnersQuery request, CancellationToken cancellationToken)
    {
        var owners = await _repository.GetOwnersAsync(
            request.Name,
            request.Page,
            request.PageSize,
            cancellationToken);

        var ownerDtos = _mapper.Map<List<OwnerDto>>(owners.Items);

        return new PagedResult<OwnerDto>(
            ownerDtos,
            owners.Page,
            owners.PageSize,
            owners.TotalCount);
    }
}
