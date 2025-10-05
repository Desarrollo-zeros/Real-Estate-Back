using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.Owners.Commands;

public class UpdateOwnerCommandHandler : IRequestHandler<UpdateOwnerCommand, Result<Unit>>
{
    private readonly IOwnerReadRepository _readRepository;
    private readonly IOwnerWriteRepository _writeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _fileStorageService;

    public UpdateOwnerCommandHandler(
        IOwnerReadRepository readRepository,
        IOwnerWriteRepository writeRepository,
        IUnitOfWork unitOfWork,
        IFileStorageService fileStorageService)
    {
        _readRepository = readRepository;
        _writeRepository = writeRepository;
        _unitOfWork = unitOfWork;
        _fileStorageService = fileStorageService;
    }

    public async Task<Result<Unit>> Handle(UpdateOwnerCommand request, CancellationToken cancellationToken)
    {
        var owner = await _readRepository.GetByIdAsync(request.Id, cancellationToken);
        if (owner == null)
        {
            return Result.Failure<Unit>("Owner not found");
        }

        string? photoUrl = owner.Photo;

        // If new photo is provided as base64, save it and delete the old one
        if (!string.IsNullOrWhiteSpace(request.Photo) && request.Photo != owner.Photo)
        {
            try
            {
                // Save new photo
                photoUrl = await _fileStorageService.SaveFileAsync(request.Photo, "owners", cancellationToken);

                // Delete old photo if it exists
                if (!string.IsNullOrWhiteSpace(owner.Photo))
                {
                    await _fileStorageService.DeleteFileAsync(owner.Photo, cancellationToken);
                }
            }
            catch (ArgumentException ex)
            {
                return Result.Failure<Unit>($"Invalid photo format: {ex.Message}");
            }
            catch (Exception ex)
            {
                return Result.Failure<Unit>($"Failed to save photo: {ex.Message}");
            }
        }

        owner.Update(request.Name, request.Address, request.Birthday, photoUrl);

        await _writeRepository.UpdateAsync(owner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
