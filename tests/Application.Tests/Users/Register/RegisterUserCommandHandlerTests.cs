using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Tests.Common.Builders;
using Application.Users.Register;
using Domain.Entities;
using Moq;
using SharedKernel;
using Xunit;

namespace Application.Tests.Users.Register;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();

    [Fact]
    public async Task Handle_WhenEmailNotUnique_ReturnsConflict()
    {
        // Arrange
        var existing = UserBuilder.CreateWithEmail("a@b.com");
        var users = new List<User> { existing };

        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(users);
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var passwordHasher = new Mock<IPasswordHasher>();
        var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();

        var handler = new RegisterUserCommandHandler(_contextMock.Object, passwordHasher.Object, dateTimeProvider.Object);

        // Act
        var result = await handler.Handle(new RegisterUserCommand(existing.Email, "other", "p"), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User.EmailNotUnique", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenNewUser_CreatesAndReturnsId()
    {
        // Arrange
        var users = new List<User>();
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(users);
        usersSet.Setup(u => u.Add(It.IsAny<User>())).Callback<User>(users.Add);

        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var passwordHasher = new Mock<IPasswordHasher>();
        passwordHasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");

        var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();
        dateTimeProvider.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);

        var handler = new RegisterUserCommandHandler(_contextMock.Object, passwordHasher.Object, dateTimeProvider.Object);

        // Act
        var result = await handler.Handle(new RegisterUserCommand("new@b.com", "newuser", "p@ssW0rd!"), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);
        Assert.Single(users);
        Assert.Equal("new@b.com", users[0].Email);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
