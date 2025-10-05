using AutoMapper;
using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.DTOs;

namespace RealEstate.Application.Owners.Queries.GetOwnerById;

public class GetOwnerByIdQueryHandler : IRequestHandler<GetOwnerByIdQuery, OwnerDto?>
{
    private readonly IOwnerReadRepository _ownerRepository;
    private readonly IMapper _mapper;

    public GetOwnerByIdQueryHandler(IOwnerReadRepository ownerRepository, IMapper mapper)
    {
        _ownerRepository = ownerRepository;
        _mapper = mapper;
    }

    public async Task<OwnerDto?> Handle(GetOwnerByIdQuery request, CancellationToken cancellationToken)
    {
        var owner = await _ownerRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (owner == null)
            return null;

        return _mapper.Map<OwnerDto>(owner);
    }
}
