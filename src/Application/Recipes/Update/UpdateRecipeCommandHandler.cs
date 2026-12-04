using Application.Abstractions.Authentication;
using Application.Abstractions.Authorization;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Common.Recipes;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Recipes.Update;

internal sealed class UpdateRecipeCommandHandler(IApplicationDbContext dbContext, IAuthorizationService authorizationService, IDateTimeProvider dateTimeProvider)
    : ICommandHandler<UpdateRecipeCommand, RecipeResponse>
{
    public async Task<Result<RecipeResponse>> Handle(UpdateRecipeCommand command, CancellationToken cancellationToken)
    {
        var recipe = await dbContext.Recipes
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == command.RecipeId, cancellationToken);

        if (recipe is null)
        {
            return Result.Failure<RecipeResponse>(RecipeErrors.NotFound(command.RecipeId));
        }

        var authorizationResult = authorizationService.EnsureOwner(recipe.CreatedByUserId);

        if (authorizationResult.IsFailure)
        {
            return Result.Failure<RecipeResponse>(authorizationResult.Error);
        }

        if (command.Title is not null) recipe.Title = command.Title;
        if (command.Description is not null) recipe.Description = command.Description;
        if (command.PreparationTime.HasValue) recipe.PreparationTime = command.PreparationTime.Value;
        if (command.CookingTime.HasValue) recipe.CookingTime = command.CookingTime.Value;
        if (command.Servings.HasValue) recipe.Servings = command.Servings.Value;

        if (command.Instructions is not null)
        {
            recipe.Instructions = new List<string>(command.Instructions);
        }

        if (command.Ingredients is not null)
        {
            var result = UpdateIngredients(recipe, command.Ingredients, dbContext);
            if (result.IsFailure)
            {
                return Result.Failure<RecipeResponse>(result.Error);
            }
        }

        recipe.UpdatedAt = dateTimeProvider.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new RecipeResponse
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            Ingredients = recipe.Ingredients.Select(i => new IngredientDto
            {
                Id = i.Id,
                Name = i.Name,
                Quantity = i.Quantity,
                Unit = i.Unit
            }).ToList(),
            PreparationTime = recipe.PreparationTime,
            CookingTime = recipe.CookingTime,
            Servings = recipe.Servings
        };

        return response;
    }

    private static Result UpdateIngredients(Recipe recipe, List<UpdateIngredientDto> incomingIngredients, IApplicationDbContext dbContext)
    {
        var incomingIds = incomingIngredients
            .Where(i => i.Id.HasValue && i.Id.Value != Guid.Empty)
            .Select(i => i.Id!.Value)
            .ToHashSet();

        var existingIngredientsDict = recipe.Ingredients.ToDictionary(i => i.Id);

        foreach (var incomingIngredient in incomingIngredients.Where(i => i.Id.HasValue && i.Id.Value != Guid.Empty))
        {
            if (!existingIngredientsDict.ContainsKey(incomingIngredient.Id!.Value))
            {
                return Result.Failure(RecipeErrors.InvalidIngredient(incomingIngredient.Id!.Value));
            }
        }

        var ingredientsToRemove = recipe.Ingredients.Where(i => !incomingIds.Contains(i.Id)).ToList();
        if (ingredientsToRemove.Count > 0)
        {
            foreach (var ingredient in ingredientsToRemove)
            {
                recipe.Ingredients.Remove(ingredient);
            }
            dbContext.Ingredients.RemoveRange(ingredientsToRemove);
        }

        foreach (var incomingIngredient in incomingIngredients)
        {
            if (incomingIngredient.Id.HasValue && incomingIngredient.Id.Value != Guid.Empty)
            {
                var existingIngredient = existingIngredientsDict[incomingIngredient.Id.Value];
                if (incomingIngredient.Name is not null) existingIngredient.Name = incomingIngredient.Name;
                if (incomingIngredient.Quantity.HasValue) existingIngredient.Quantity = incomingIngredient.Quantity.Value;
                if (incomingIngredient.Unit is not null) existingIngredient.Unit = incomingIngredient.Unit;
            }
            else
            {
                var newIngredient = new Ingredient
                {
                    Id = Guid.NewGuid(),
                    Name = incomingIngredient.Name ?? string.Empty,
                    Quantity = incomingIngredient.Quantity ?? 0,
                    Unit = incomingIngredient.Unit ?? string.Empty,
                    RecipeId = recipe.Id
                };
                recipe.Ingredients.Add(newIngredient);
                dbContext.Ingredients.Add(newIngredient);
            }
        }

        return Result.Success();
    }
}
