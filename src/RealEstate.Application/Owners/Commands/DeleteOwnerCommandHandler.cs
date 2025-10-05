using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Owners.Commands;

public class DeleteOwnerCommandHandler : IRequestHandler<DeleteOwnerCommand, Result<Unit>>
{
    private readonly IOwnerReadRepository _readRepository;
    private readonly IOwnerWriteRepository _writeRepository;
    private readonly IPropertyReadRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOwnerCommandHandler(
        IOwnerReadRepository readRepository,
        IOwnerWriteRepository writeRepository,
        IPropertyReadRepository propertyRepository,
        IUnitOfWork unitOfWork)
    {
        _readRepository = readRepository;
        _writeRepository = writeRepository;
        _propertyRepository = propertyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Unit>> Handle(DeleteOwnerCommand request, CancellationToken cancellationToken)
    {
        var owner = await _readRepository.GetByIdAsync(request.Id, cancellationToken);
        if (owner == null)
        {
            return Result.Failure<Unit>("Owner not found");
        }

        // Check if owner has properties
        var hasProperties = await _propertyRepository.OwnerHasPropertiesAsync(request.Id, cancellationToken);
        if (hasProperties)
        {
            return Result.Failure<Unit>("Cannot delete owner with existing properties");
        }

        await _writeRepository.DeleteAsync(owner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
