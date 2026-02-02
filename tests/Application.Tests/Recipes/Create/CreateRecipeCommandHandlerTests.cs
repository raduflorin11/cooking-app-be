using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Common.Ingredient;
using Application.Recipes.Create;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
namespace Application.Tests.Recipes.Create;

public class CreateRecipeCommandHandlerTests
{
    private sealed class TestApplicationDbContext : DbContext, IApplicationDbContext
    {
        public TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Recipe> Recipes { get; set; } = null!;
        public DbSet<Ingredient> Ingredients { get; set; } = null!;

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => base.SaveChangesAsync(cancellationToken);
    }

    private static DbContextOptions<TestApplicationDbContext> GetOptions(string dbName) =>
        new DbContextOptionsBuilder<TestApplicationDbContext>().UseInMemoryDatabase(dbName).Options;

    [Fact]
    public async Task Handle_WhenUserMissing_ReturnsNotFound()
    {
        var options = GetOptions("createrecipeusernotfound");

        await using var ctx = new TestApplicationDbContext(options);

        var userContext = new Mock<IUserContext>();
        userContext.SetupGet(x => x.UserId).Returns(Guid.NewGuid());

        var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();
        dateTimeProvider.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);

        var handler = new CreateRecipeCommandHandler(ctx, userContext.Object, dateTimeProvider.Object);

        var command = new CreateRecipeCommand(
            "Title",
            "Description",
            new List<string> { "Step 1" },
            TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(20),
            2,
            new List<IngredientDto> { new IngredientDto { Name = "Sugar", Quantity = 1, Unit = "tbsp" } });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenValid_CreatesRecipe()
    {
        var options = GetOptions("createrecipesuccess");
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", Username = "user", PasswordHash = "hash" };
        var now = DateTime.UtcNow;

        await using (var ctx = new TestApplicationDbContext(options))
        {
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync(CancellationToken.None);
        }

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var userContext = new Mock<IUserContext>();
            userContext.SetupGet(x => x.UserId).Returns(user.Id);

            var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();
            dateTimeProvider.SetupGet(d => d.UtcNow).Returns(now);

            var handler = new CreateRecipeCommandHandler(ctx, userContext.Object, dateTimeProvider.Object);

            var command = new CreateRecipeCommand(
                "Title",
                "Description",
                new List<string> { "Step 1", "Step 2" },
                TimeSpan.FromMinutes(10),
                TimeSpan.FromMinutes(20),
                2,
                new List<IngredientDto> { new IngredientDto { Name = "Sugar", Quantity = 1, Unit = "tbsp" } });

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotEqual(Guid.Empty, result.Value);
        }

        await using (var ctx = new TestApplicationDbContext(options))
        {
            var recipe = await ctx.Recipes.Include(r => r.Ingredients).SingleAsync();

            Assert.Equal(user.Id, recipe.CreatedByUserId);
            Assert.Equal("Title", recipe.Title);
            Assert.Single(recipe.Ingredients);
            Assert.NotEqual(Guid.Empty, recipe.Ingredients.First().Id);
        }
    }
}
