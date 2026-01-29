using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Users.Register;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using SharedKernel;
using Xunit;

namespace Application.Tests.Users.Register;

public class RegisterUserCommandHandlerTests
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
    public async Task Handle_WhenEmailNotUnique_ReturnsConflict()
    {
        var options = GetOptions("registernotunique");
        var existing = new User { Id = Guid.NewGuid(), Email = "a@b.com", Username = "u", PasswordHash = "h" };

        await using (var ctx = new TestApplicationDbContext(options))
        {
            ctx.Users.Add(existing);
            await ctx.SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var passwordHasher = new Mock<IPasswordHasher>();
            var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();

            var handler = new RegisterUserCommandHandler(ctx, passwordHasher.Object, dateTimeProvider.Object);

            var result = await handler.Handle(new RegisterUserCommand(existing.Email, "other", "p"), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("User.EmailNotUnique", result.Error.Code);
        }
    }

    [Fact]
    public async Task Handle_WhenNewUser_CreatesAndReturnsId()
    {
        var options = GetOptions("registersuccess");

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var passwordHasher = new Mock<IPasswordHasher>();
            passwordHasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");

            var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();
            dateTimeProvider.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);

            var handler = new RegisterUserCommandHandler(ctx, passwordHasher.Object, dateTimeProvider.Object);

            var result = await handler.Handle(new RegisterUserCommand("new@b.com", "newuser", "p@ssW0rd!"), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotEqual(Guid.Empty, result.Value);
        }
    }
}
