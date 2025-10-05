using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.PropertyTraces.Commands.CreatePropertyTrace;

public class CreatePropertyTraceCommandHandler : IRequestHandler<CreatePropertyTraceCommand, Result<string>>
{
    private readonly IPropertyTraceWriteRepository _traceRepository;
    private readonly IPropertyReadRepository _propertyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePropertyTraceCommandHandler(
        IPropertyTraceWriteRepository traceRepository,
        IPropertyReadRepository propertyRepository,
        IUnitOfWork unitOfWork)
    {
        _traceRepository = traceRepository;
        _propertyRepository = propertyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(CreatePropertyTraceCommand request, CancellationToken cancellationToken)
    {
        // Verify property exists
        var property = await _propertyRepository.GetByIdAsync(request.IdProperty, cancellationToken);
        if (property == null)
            return Result.Failure<string>("Property not found");

        var trace = new PropertyTrace(
            Guid.NewGuid().ToString(),
            request.IdProperty,
            request.DateSale,
            request.Name,
            request.Value,
            request.Tax
        );

        await _traceRepository.AddAsync(trace, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(trace.Id);
    }
}
