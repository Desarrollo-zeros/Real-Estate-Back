using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Owners.Commands;

public class CreateOwnerCommandHandler : IRequestHandler<CreateOwnerCommand, Result<string>>
{
    private readonly IOwnerWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _fileStorageService;

    public CreateOwnerCommandHandler(
        IOwnerWriteRepository repository, 
        IUnitOfWork unitOfWork,
        IFileStorageService fileStorageService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result<string>> Handle(CreateOwnerCommand request, CancellationToken cancellationToken)
    {
        string? photoUrl = null;

        // If photo is provided as base64, save it to storage
        if (!string.IsNullOrWhiteSpace(request.Photo))
        {
            try
            {
                photoUrl = await _fileStorageService.SaveFileAsync(request.Photo, "owners", cancellationToken);
            }
            catch (ArgumentException ex)
            {
                return Result.Failure<string>($"Invalid photo format: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Failure<string>($"Failed to save photo: {ex.Message}");
            }
        }

        var owner = new Owner(
            Guid.NewGuid().ToString(),
            request.Name,
            request.Address,
            request.Birthday,
            photoUrl
        );

        await _repository.AddAsync(owner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(owner.Id);
    }
}
