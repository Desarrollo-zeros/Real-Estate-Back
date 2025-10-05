using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Application.Owners.Queries;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Owners.Queries;

[TestFixture]
public class GetOwnersQueryHandlerTests
{
    private IOwnerReadRepository _ownerRepository = null!;
    private IMapper _mapper = null!;
    private GetOwnersQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _ownerRepository = Substitute.For<IOwnerReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetOwnersQueryHandler(_ownerRepository, _mapper);
    }

    [Test]
    public async Task Handle_ShouldReturnPagedOwners()
    {
        // Arrange
        var owners = new List<Owner>
        {
            new Owner("1", "John Doe", "Address 1", DateTime.Now, "photo1.jpg"),
            new Owner("2", "Jane Doe", "Address 2", DateTime.Now, "photo2.jpg")
        };
        var ownerDtos = new List<OwnerDto>
        {
            new OwnerDto { IdOwner = "1", Name = "John Doe" },
            new OwnerDto { IdOwner = "2", Name = "Jane Doe" }
        };

        var pagedResult = new PagedResult<Owner>(owners, 1, 10, 2);

        _ownerRepository.GetOwnersAsync(null, 1, 10, Arg.Any<CancellationToken>())
            .Returns(pagedResult);
        _mapper.Map<List<OwnerDto>>(pagedResult.Items).Returns(ownerDtos);

        var query = new GetOwnersQuery(null, 1, 10);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.Page.Should().Be(1);
    }
}
