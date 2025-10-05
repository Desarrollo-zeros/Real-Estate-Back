using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Properties.Commands.CreateProperty;

public class CreatePropertyCommandHandler : IRequestHandler<CreatePropertyCommand, Result<string>>
{
    private readonly IPropertyWriteRepository _propertyWriteRepository;
    private readonly IOwnerRepository _ownerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditLogService _auditLogService;
    private readonly ICurrentUserProvider _currentUserProvider;

    public CreatePropertyCommandHandler(
        IPropertyWriteRepository propertyWriteRepository,
        IOwnerRepository ownerRepository,
        IUnitOfWork unitOfWork,
        IAuditLogService auditLogService,
        ICurrentUserProvider currentUserProvider)
    {
        _propertyWriteRepository = propertyWriteRepository;
        _ownerRepository = ownerRepository;
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _currentUserProvider = currentUserProvider;
    }

    public async Task<Result<string>> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
    {
        // Validate owner exists
        var ownerExists = await _ownerRepository.ExistsAsync(request.IdOwner, cancellationToken);
        if (!ownerExists)
            return Result.Failure<string>("Owner not found");

        try
        {
            var Id = Guid.NewGuid().ToString();
            var property = new Property(
                Id,
                request.Name,
                request.Address,
                request.Price,
                request.CodeInternal,
                request.Year,
                request.IdOwner);

            await _propertyWriteRepository.AddAsync(property, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await _auditLogService.LogAsync(
                "CREATE",
                "Property",
                Id,
                _currentUserProvider.UserId,
                request,
                cancellationToken);

            return Result.Success(Id);
        }
        catch (Exception ex)
        {
            return Result.Failure<string>($"Failed to create property: {ex.Message}");
        }
    }
}
