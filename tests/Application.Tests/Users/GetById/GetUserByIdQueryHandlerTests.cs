using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Users.GetById;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Application.Tests.Users.GetById;

public class GetUserByIdQueryHandlerTests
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
    public async Task Handle_WhenUserIdDoesNotMatch_ReturnsUnauthorized()
    {
        var options = GetOptions("notauthorized");
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Username = "u", PasswordHash = "h" };

        await using (var ctx = new TestApplicationDbContext(options))
        {
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var userContext = new Mock<IUserContext>();
            userContext.SetupGet(x => x.UserId).Returns(Guid.NewGuid());

            var handler = new GetUserByIdQueryHandler(ctx, userContext.Object);

            var result = await handler.Handle(new GetUserByIdQuery(user.Id), CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Users.Unauthorized", result.Error.Code);
        }
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsNotFound()
    {
        var options = GetOptions("notfound");

        await using var ctx = new TestApplicationDbContext(options);

        var userId = Guid.NewGuid();
        var userContext = new Mock<IUserContext>();
        userContext.SetupGet(x => x.UserId).Returns(userId);

        var handler = new GetUserByIdQueryHandler(ctx, userContext.Object);

        var result = await handler.Handle(new GetUserByIdQuery(userId), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenUserExists_ReturnsUser()
    {
        var options = GetOptions("exists");
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Username = "u", PasswordHash = "h" };

        await using (var ctx = new TestApplicationDbContext(options))
        {
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var userContext = new Mock<IUserContext>();
            userContext.SetupGet(x => x.UserId).Returns(user.Id);

            var handler = new GetUserByIdQueryHandler(ctx, userContext.Object);

            var result = await handler.Handle(new GetUserByIdQuery(user.Id), CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal(user.Id, result.Value.Id);
            Assert.Equal(user.Email, result.Value.Email);
        }
    }
}
