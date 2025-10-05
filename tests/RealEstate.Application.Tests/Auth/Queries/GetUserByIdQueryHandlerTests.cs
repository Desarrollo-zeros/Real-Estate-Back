using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Auth.Queries.GetUserById;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.DTOs;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Auth.Queries;

[TestFixture]
public class GetUserByIdQueryHandlerTests
{
    private IUserReadRepository _userRepository = null!;
    private IMapper _mapper = null!;
    private GetUserByIdQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = Substitute.For<IUserReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetUserByIdQueryHandler(_userRepository, _mapper);
    }

    [Test]
    public async Task Handle_WithExistingId_ShouldReturnUser()
    {
        // Arrange
        var userId = "user-123";
        var user = new User(userId, "johndoe", "john@example.com", "hash", "John Doe", new List<string> { "Viewer" });
        var userDto = new UserDto { UserId = userId, Username = "johndoe", Email = "john@example.com" };
        var query = new GetUserByIdQuery(userId);

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _mapper.Map<UserDto>(user).Returns(userDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.UserId.Should().Be(userId);
        result.Value.Username.Should().Be("johndoe");
    }

    [Test]
    public async Task Handle_WithNonExistentId_ShouldReturnNull()
    {
        // Arrange
        var query = new GetUserByIdQuery("user-999");

        _userRepository.GetByIdAsync("user-999", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("User not found");
    }
}
