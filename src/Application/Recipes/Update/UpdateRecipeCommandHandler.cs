using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Common.Recipes;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Recipes.Update;

internal sealed class UpdateRecipeCommandHandler(IApplicationDbContext dbContext, IUserContext userContext)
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

        if (recipe.CreatedByUserId != userContext.UserId)
        {
            return Result.Failure<RecipeResponse>(RecipeErrors.Unauthorised());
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
            var incomingIngredients = command.Ingredients;
            var originalIngredientIds = recipe.Ingredients.Select(i => i.Id).ToHashSet();

            // Update or add
            foreach (var incomingIngredient in incomingIngredients)
            {
                if (incomingIngredient.Id.HasValue)
                {
                    var existingIngredient = recipe.Ingredients.FirstOrDefault(i => i.Id == incomingIngredient.Id.Value);
                    if (existingIngredient is null)
                    {
                        return Result.Failure<RecipeResponse>(RecipeErrors.InvalidIngredient(incomingIngredient.Id.Value));
                    }

                    if (incomingIngredient.Name is not null) existingIngredient.Name = incomingIngredient.Name;
                    if (incomingIngredient.Quantity.HasValue) existingIngredient.Quantity = incomingIngredient.Quantity.Value;
                    if (incomingIngredient.Unit is not null) existingIngredient.Unit = incomingIngredient.Unit;
                }
                else
                {
                    recipe.Ingredients.Add(new Ingredient
                    {
                        Id = Guid.NewGuid(),
                        Name = incomingIngredient.Name ?? string.Empty,
                        Quantity = incomingIngredient.Quantity ?? 0,
                        Unit = incomingIngredient.Unit ?? string.Empty,
                        RecipeId = recipe.Id
                    });
                }
            }

            // Remove
            var incomingIds = incomingIngredients.Where(i => i.Id.HasValue).Select(i => i.Id!.Value).ToHashSet();
            var ingredientsToRemove = recipe.Ingredients.Where(i => originalIngredientIds.Contains(i.Id) && !incomingIds.Contains(i.Id)).ToList();

            foreach (var removeIngredient in ingredientsToRemove)
            {
                recipe.Ingredients.Remove(removeIngredient);
            }
        }

        recipe.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        var response = new RecipeResponse
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            Ingredients = recipe.Ingredients.Select(i => new IngredientDto
            {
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
}
