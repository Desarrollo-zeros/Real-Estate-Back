using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Application.PropertyTraces.Queries.GetPropertyTraces;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.PropertyTraces.Queries;

[TestFixture]
public class GetPropertyTracesQueryHandlerTests
{
    private IPropertyTraceReadRepository _traceRepository = null!;
    private IMapper _mapper = null!;
    private GetPropertyTracesQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _traceRepository = Substitute.For<IPropertyTraceReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetPropertyTracesQueryHandler(_traceRepository, _mapper);
    }

    [Test]
    public async Task Handle_ShouldReturnPagedTraces()
    {
        // Arrange
        var traces = new List<PropertyTrace>
        {
            new PropertyTrace("1", "property-1", DateTime.Now, "Sale 1", 100000m, 2000m),
            new PropertyTrace("2", "property-1", DateTime.Now, "Sale 2", 150000m, 3000m)
        };
        var traceDtos = new List<PropertyTraceDto>
        {
            new PropertyTraceDto { Id = "1", Name = "Sale 1", Value = 100000m },
            new PropertyTraceDto { Id = "2", Name = "Sale 2", Value = 150000m }
        };

        _traceRepository.GetByIdListAsync("property-1", Arg.Any<CancellationToken>())
            .Returns(traces);
        _mapper.Map<IReadOnlyList<PropertyTraceDto>>(traces).Returns(traceDtos);

        var query = new GetPropertyTracesQuery("property-1");

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
    }
}
