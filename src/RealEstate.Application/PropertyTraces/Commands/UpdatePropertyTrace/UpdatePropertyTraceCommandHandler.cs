using MediatR;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;

namespace RealEstate.Application.PropertyTraces.Commands.UpdatePropertyTrace;

public class UpdatePropertyTraceCommandHandler : IRequestHandler<UpdatePropertyTraceCommand, Result<Unit>>
{
    private readonly IPropertyTraceReadRepository _readRepository;
    private readonly IPropertyTraceWriteRepository _writeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePropertyTraceCommandHandler(
        IPropertyTraceReadRepository readRepository,
        IPropertyTraceWriteRepository writeRepository,
        IUnitOfWork unitOfWork)
    {
        _readRepository = readRepository;
        _writeRepository = writeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Unit>> Handle(UpdatePropertyTraceCommand request, CancellationToken cancellationToken)
    {
        var trace = await _readRepository.GetByIdAsync(request.Id, cancellationToken);
        if (trace == null)
        {
            return Result.Failure<Unit>("Property trace not found");
        }

        trace.UpdateDetails(request.DateSale, request.Name, request.Value, request.Tax);

        await _writeRepository.UpdateAsync(trace, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(Unit.Value);
    }
}
