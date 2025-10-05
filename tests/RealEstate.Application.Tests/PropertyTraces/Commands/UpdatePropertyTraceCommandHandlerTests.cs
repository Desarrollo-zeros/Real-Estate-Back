using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.PropertyTraces.Commands.UpdatePropertyTrace;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.PropertyTraces.Commands;

[TestFixture]
public class UpdatePropertyTraceCommandHandlerTests
{
    private IPropertyTraceReadRepository _traceReadRepository = null!;
    private IPropertyTraceWriteRepository _traceWriteRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private UpdatePropertyTraceCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _traceReadRepository = Substitute.For<IPropertyTraceReadRepository>();
        _traceWriteRepository = Substitute.For<IPropertyTraceWriteRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new UpdatePropertyTraceCommandHandler(
            _traceReadRepository,
            _traceWriteRepository,
            _unitOfWork);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldUpdateTrace()
    {
        // Arrange
        var traceId = "trace-1";
        var trace = new PropertyTrace(traceId, "property-1", new DateTime(2024, 1, 1), "Original", 100000m, 2000m);
        var command = new UpdatePropertyTraceCommand(
            traceId,
            new DateTime(2024, 6, 15),
            "Updated Sale",
            150000m,
            3000m);

        _traceReadRepository.GetByIdAsync(traceId, Arg.Any<CancellationToken>())
            .Returns(trace);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        trace.Name.Should().Be("Updated Sale");
        trace.Value.Should().Be(150000m);
        await _traceWriteRepository.Received(1)
            .UpdateAsync(trace, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentTrace_ShouldReturnFailure()
    {
        // Arrange
        var command = new UpdatePropertyTraceCommand(
            "trace-999",
            DateTime.Now,
            "Sale",
            100000m,
            2000m);

        _traceReadRepository.GetByIdAsync("trace-999", Arg.Any<CancellationToken>())
            .Returns((PropertyTrace?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Property trace not found");
    }
}
