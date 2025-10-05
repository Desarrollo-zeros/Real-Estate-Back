using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.DTOs;
using RealEstate.Application.PropertyTraces.Queries.GetPropertyTraceById;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.PropertyTraces.Queries;

[TestFixture]
public class GetPropertyTraceByIdQueryHandlerTests
{
    private IPropertyTraceReadRepository _traceRepository = null!;
    private IMapper _mapper = null!;
    private GetPropertyTraceByIdQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _traceRepository = Substitute.For<IPropertyTraceReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetPropertyTraceByIdQueryHandler(_traceRepository, _mapper);
    }

    [Test]
    public async Task Handle_WithExistingId_ShouldReturnTrace()
    {
        // Arrange
        var traceId = "trace-1";
        var trace = new PropertyTrace(traceId, "property-1", DateTime.Now, "Sale", 100000m, 2000m);
        var traceDto = new PropertyTraceDto { Id = traceId, Name = "Sale", Value = 100000m };
        var query = new GetPropertyTraceByIdQuery(traceId);

        _traceRepository.GetByIdAsync(traceId, Arg.Any<CancellationToken>())
            .Returns(trace);
        _mapper.Map<PropertyTraceDto>(trace).Returns(traceDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(traceId);
    }

    [Test]
    public async Task Handle_WithNonExistentId_ShouldReturnNull()
    {
        // Arrange
        var query = new GetPropertyTraceByIdQuery("trace-999");

        _traceRepository.GetByIdAsync("trace-999", Arg.Any<CancellationToken>())
            .Returns((PropertyTrace?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
