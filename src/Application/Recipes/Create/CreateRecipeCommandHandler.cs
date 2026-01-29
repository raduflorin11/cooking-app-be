using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Users;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Recipes.Create;

internal sealed class CreateRecipeCommandHandler(IApplicationDbContext context, IUserContext userContext, IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateRecipeCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateRecipeCommand command, CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;

        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.Failure<Guid>(UserErrors.NotFound(userId));
        }

        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Description = command.Description,
            Instructions = command.Instructions,
            PreparationTime = command.PreparationTime,
            CookingTime = command.CookingTime,
            Servings = command.Servings,
            Ingredients = command.Ingredients
                .Select(i => new Ingredient
                {
                    Id = Guid.NewGuid(),
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit
                })
                .ToList(),
            CreatedByUserId = user.Id,
            CreatedAt = dateTimeProvider.UtcNow,
        };

        context.Recipes.Add(recipe);

        await context.SaveChangesAsync(cancellationToken);

        return recipe.Id;
    }
}
