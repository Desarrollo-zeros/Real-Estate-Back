using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.DeleteProperty;

public class DeletePropertyCommandHandler : IRequestHandler<DeletePropertyCommand, Result>
{
    private readonly IPropertyReadRepository _propertyReadRepository;
    private readonly IPropertyWriteRepository _propertyWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogService _auditLogService;
    private readonly ICurrentUserProvider _currentUserProvider;

    public DeletePropertyCommandHandler(
        IPropertyReadRepository propertyReadRepository,
        IPropertyWriteRepository propertyWriteRepository,
        IUnitOfWork unitOfWork,
        IAuditLogService auditLogService,
        ICurrentUserProvider currentUserProvider)
    {
        _propertyReadRepository = propertyReadRepository;
        _propertyWriteRepository = propertyWriteRepository;
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _currentUserProvider = currentUserProvider;
    }

    public async Task<Result> Handle(DeletePropertyCommand request, CancellationToken cancellationToken)
    {
        var property = await _propertyReadRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (property == null)
            return Result.Failure("Property not found");

        try
        {
            property.MarkAsDeleted();
            await _propertyWriteRepository.UpdateAsync(property, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditLogService.LogAsync(
                "DELETE",
                "Property",
                request.Id,
                _currentUserProvider.UserId,
                null,
                cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Failed to delete property: {ex.Message}");
        }
    }
}
