using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.RemovePropertyImage;

public class RemovePropertyImageCommandHandler : IRequestHandler<RemovePropertyImageCommand, Result>
{
    private readonly IPropertyReadRepository _propertyReadRepository;
    private readonly IPropertyWriteRepository _propertyWriteRepository;
    private readonly IPropertyImageWriteRepository _imageWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogService _auditLogService;
    private readonly ICurrentUserProvider _currentUserProvider;

    public RemovePropertyImageCommandHandler(
        IPropertyReadRepository propertyReadRepository,
        IPropertyWriteRepository propertyWriteRepository,
        IPropertyImageWriteRepository imageWriteRepository,
        IUnitOfWork unitOfWork,
        IAuditLogService auditLogService,
        ICurrentUserProvider currentUserProvider)
    {
        _propertyReadRepository = propertyReadRepository;
        _propertyWriteRepository = propertyWriteRepository;
        _imageWriteRepository = imageWriteRepository;
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _currentUserProvider = currentUserProvider;
    }

    public async Task<Result> Handle(RemovePropertyImageCommand request, CancellationToken cancellationToken)
    {
        var property = await _propertyReadRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (property == null)
            return Result.Failure("Property not found");

        // Get the image from the property's collection (already tracked)
        var image = property.Images.FirstOrDefault(img => img.Id == request.ImageId);
        
        if (image == null)
            return Result.Failure("Image not found");

        try
        {
            // Remove image from property's collection
            property.RemoveImage(request.ImageId);
            
            // Delete the image entity
            await _imageWriteRepository.DeleteAsync(image, cancellationToken);
            
            // Update property (this will update the relationship)
            await _propertyWriteRepository.UpdateAsync(property, cancellationToken);
            
            // Save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditLogService.LogAsync(
                "REMOVE_IMAGE",
                "Property",
                request.Id,
                _currentUserProvider.UserId,
                request,
                cancellationToken);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Failed to remove image: {ex.Message}");
        }
    }
}
