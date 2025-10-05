using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Application.PropertyTraces.Queries.GetAllPropertyTraces;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.PropertyTraces.Queries;

[TestFixture]
public class GetAllPropertyTracesQueryHandlerTests
{
    private IPropertyTraceReadRepository _traceRepository = null!;
    private IMapper _mapper = null!;
    private GetAllPropertyTracesQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _traceRepository = Substitute.For<IPropertyTraceReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetAllPropertyTracesQueryHandler(_traceRepository, _mapper);
    }

    [Test]
    public async Task Handle_ShouldReturnAllTraces()
    {
        // Arrange
        var traces = new List<PropertyTrace>
        {
            new PropertyTrace("1", "property-1", DateTime.Now, "Sale 1", 100000m, 2000m),
            new PropertyTrace("2", "property-2", DateTime.Now, "Sale 2", 150000m, 3000m)
        };
        var pagedResult = new PagedResult<PropertyTrace>(traces, 1, 10, 2);
        var traceDtos = new List<PropertyTraceDto>
        {
            new PropertyTraceDto { Id = "1", Name = "Sale 1" },
            new PropertyTraceDto { Id = "2", Name = "Sale 2" }
        };

        _traceRepository.GetAllAsync(1, 10, Arg.Any<CancellationToken>())
            .Returns(pagedResult);
        _mapper.Map<IReadOnlyList<PropertyTraceDto>>(traces).Returns(traceDtos);

        var query = new GetAllPropertyTracesQuery(1, 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }
}
