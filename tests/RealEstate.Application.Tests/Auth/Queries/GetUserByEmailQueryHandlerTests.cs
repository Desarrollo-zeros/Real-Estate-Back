using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Auth.Queries.GetUserByEmail;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Domain.Entities;
using AutoMapper;

namespace RealEstate.Application.Tests.Auth.Queries;

[TestFixture]
public class GetUserByEmailQueryHandlerTests
{
    private IUserReadRepository _userRepository = null!;
    private IMapper _mapper = null!;
    private GetUserByEmailQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = Substitute.For<IUserReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetUserByEmailQueryHandler(_userRepository, _mapper);
    }

    [Test]
    public async Task Handle_WithExistingEmail_ShouldReturnUser()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var user = new User(userId, "johndoe", "john@example.com", "hash", "John Doe", new List<string> { "Viewer" });
        var userDto = new UserDto { UserId = userId, Username = "johndoe", Email = "john@example.com", Name = "John Doe", Roles = new List<string> { "Viewer" } };
        var query = new GetUserByEmailQuery("john@example.com");

        _userRepository.GetByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(user);
        _mapper.Map<UserDto>(user).Returns(userDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Email.Should().Be("john@example.com");
        result.Value.Username.Should().Be("johndoe");
    }

    [Test]
    public async Task Handle_WithNonExistentEmail_ShouldReturnFailure()
    {
        // Arrange
        var query = new GetUserByEmailQuery("nonexistent@example.com");

        _userRepository.GetByEmailAsync("nonexistent@example.com", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("User not found");
    }
}
