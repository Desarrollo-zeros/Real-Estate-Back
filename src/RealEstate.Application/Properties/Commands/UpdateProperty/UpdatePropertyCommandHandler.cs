using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.UpdateProperty;

public class UpdatePropertyCommandHandler : IRequestHandler<UpdatePropertyCommand, Result>
{
    private readonly IPropertyReadRepository _propertyReadRepository;
    private readonly IPropertyWriteRepository _propertyWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogService _auditLogService;
    private readonly ICurrentUserProvider _currentUserProvider;

    public UpdatePropertyCommandHandler(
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

    public async Task<Result> Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
    {
        var property = await _propertyReadRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (property == null)
            return Result.Failure("Property not found");

        try
        {
            property.UpdateDetails(request.Name, request.Address, request.Price, request.Year);
            
            await _propertyWriteRepository.UpdateAsync(property, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditLogService.LogAsync(
                "UPDATE",
                "Property",
                request.Id,
                _currentUserProvider.UserId,
                request,
                cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Failed to update property: {ex.Message}");
        }
    }
}
