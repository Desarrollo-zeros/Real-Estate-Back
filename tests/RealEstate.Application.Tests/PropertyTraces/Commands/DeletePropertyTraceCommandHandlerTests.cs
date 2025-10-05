using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.PropertyTraces.Commands.DeletePropertyTrace;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.PropertyTraces.Commands;

[TestFixture]
public class DeletePropertyTraceCommandHandlerTests
{
    private IPropertyTraceReadRepository _traceReadRepository = null!;
    private IPropertyTraceWriteRepository _traceWriteRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private DeletePropertyTraceCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _traceReadRepository = Substitute.For<IPropertyTraceReadRepository>();
        _traceWriteRepository = Substitute.For<IPropertyTraceWriteRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new DeletePropertyTraceCommandHandler(
            _traceReadRepository,
            _traceWriteRepository,
            _unitOfWork);
    }

    [Test]
    public async Task Handle_WithValidId_ShouldDeleteTrace()
    {
        // Arrange
        var traceId = "trace-1";
        var trace = new PropertyTrace(traceId, "property-1", DateTime.Now, "Sale", 100000m, 2000m);
        var command = new DeletePropertyTraceCommand(traceId);

        _traceReadRepository.GetByIdAsync(traceId, Arg.Any<CancellationToken>())
            .Returns(trace);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        await _traceWriteRepository.Received(1)
            .DeleteAsync(trace, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentTrace_ShouldReturnFailure()
    {
        // Arrange
        var command = new DeletePropertyTraceCommand("trace-999");

        _traceReadRepository.GetByIdAsync("trace-999", Arg.Any<CancellationToken>())
            .Returns((PropertyTrace?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Property trace not found");
        await _traceWriteRepository.DidNotReceive()
            .DeleteAsync(Arg.Any<PropertyTrace>(), Arg.Any<CancellationToken>());
    }
}
