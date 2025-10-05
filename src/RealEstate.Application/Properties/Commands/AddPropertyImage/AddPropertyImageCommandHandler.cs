using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Properties.Commands.AddPropertyImage;

public class AddPropertyImageCommandHandler : IRequestHandler<AddPropertyImageCommand, Result<string>>
{
    private readonly IPropertyReadRepository _propertyReadRepository;
    private readonly IPropertyWriteRepository _propertyWriteRepository;
    private readonly IPropertyImageWriteRepository _imageRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogService _auditLogService;
    private readonly ICurrentUserProvider _currentUserProvider;
    private readonly IFileStorageService _fileStorageService;

    public AddPropertyImageCommandHandler(
        IPropertyReadRepository propertyReadRepository,
        IPropertyWriteRepository propertyWriteRepository,
        IPropertyImageWriteRepository imageRepository,
        IUnitOfWork unitOfWork,
        IAuditLogService auditLogService,
        ICurrentUserProvider currentUserProvider,
        IFileStorageService fileStorageService)
    {
        _propertyReadRepository = propertyReadRepository;
        _propertyWriteRepository = propertyWriteRepository;
        _imageRepository = imageRepository;
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _currentUserProvider = currentUserProvider;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result<string>> Handle(AddPropertyImageCommand request, CancellationToken cancellationToken)
    {
        var property = await _propertyReadRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (property == null)
            return Result.Failure<string>("Property not found");

        try
        {
            // Save image file from base64 to storage
            string fileUrl;
            try
            {
                fileUrl = await _fileStorageService.SaveFileAsync(request.File, "properties", cancellationToken);
            }
            catch (ArgumentException ex)
            {
                return Result.Failure<string>($"Invalid image format: {ex.Message}");
            }

            var imageId = Guid.NewGuid().ToString();
            var image = property.AddImage(imageId, fileUrl, request.Enabled);
            
            await _imageRepository.AddAsync(image, cancellationToken);
            await _propertyWriteRepository.UpdateAsync(property, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditLogService.LogAsync(
                "ADD_IMAGE",
                "Property",
                request.Id,
                _currentUserProvider.UserId,
                request,
                cancellationToken);

            return Result.Success(imageId);
        }
        catch (Exception ex)
        {
            return Result.Failure<string>($"Failed to add image: {ex.Message}");
        }
    }
}
