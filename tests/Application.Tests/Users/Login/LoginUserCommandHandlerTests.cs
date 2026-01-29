using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Users.Login;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using SharedKernel;
using Xunit;

namespace Application.Tests.Users.Login;

public class LoginUserCommandHandlerTests
{
    private sealed class TestApplicationDbContext : DbContext, IApplicationDbContext
    {
        public TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Recipe> Recipes { get; set; } = null!;
        public DbSet<Ingredient> Ingredients { get; set; } = null!;

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => base.SaveChangesAsync(cancellationToken);
    }

    private static DbContextOptions<TestApplicationDbContext> GetOptions(string dbName) => new DbContextOptionsBuilder<TestApplicationDbContext>().UseInMemoryDatabase(dbName).Options;

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFoundByEmail()
    {
        var options = GetOptions("loginnotfound");

        await using var ctx = new TestApplicationDbContext(options);

        var passwordHasher = new Mock<IPasswordHasher>();
        var tokenProvider = new Mock<ITokenProvider>();

        var handler = new LoginUserCommandHandler(ctx, passwordHasher.Object, tokenProvider.Object);

        var result = await handler.Handle(new LoginUserCommand("no@one.com", "p"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenPasswordIncorrect_ReturnsNotFoundByEmail()
    {
        var options = GetOptions("loginwrongpwd");
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Username = "u", PasswordHash = "correct" };

        await using (var ctx = new TestApplicationDbContext(options))
        {
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var passwordHasher = new Mock<IPasswordHasher>();
            passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var tokenProvider = new Mock<ITokenProvider>();

            var handler = new LoginUserCommandHandler(ctx, passwordHasher.Object, tokenProvider.Object);

            var result = await handler.Handle(new LoginUserCommand(user.Email, "bad"), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("User.NotFound", result.Error.Code);
        }
    }

    [Fact]
    public async Task Handle_WhenPasswordCorrect_ReturnsToken()
    {
        var options = GetOptions("loginsuccess");
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Username = "u", PasswordHash = "correct" };

        await using (var ctx = new TestApplicationDbContext(options))
        {
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var passwordHasher = new Mock<IPasswordHasher>();
            passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            var tokenProvider = new Mock<ITokenProvider>();
            tokenProvider.Setup(t => t.CreateToken(It.IsAny<User>())).Returns("token123");

            var handler = new LoginUserCommandHandler(ctx, passwordHasher.Object, tokenProvider.Object);

            var result = await handler.Handle(new LoginUserCommand(user.Email, "good"), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal("token123", result.Value);
        }
    }
}
