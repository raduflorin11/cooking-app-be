using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Common.Recipes;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Recipes.GetById;

internal sealed class GetRecipeByIdQueryHandler(IApplicationDbContext dbContext, IUserContext userContext) : IQueryHandler<GetRecipeByIdQuery, RecipeResponse>
{
    public async Task<Result<RecipeResponse>> Handle(GetRecipeByIdQuery query, CancellationToken cancellationToken)
    {
        var currentUserId = userContext.UserId;

        var recipe = await dbContext.Recipes
            .AsNoTracking()
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == query.RecipeId, cancellationToken);

        if (recipe is null)
        {
            return Result.Failure<RecipeResponse>(RecipeErrors.NotFound(query.RecipeId));
        }

        if (recipe.CreatedByUserId != currentUserId)
        {
            return Result.Failure<RecipeResponse>(RecipeErrors.Unauthorised());
        }

        var response = new RecipeResponse
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            PreparationTime = recipe.PreparationTime,
            CookingTime = recipe.CookingTime,
            Servings = recipe.Servings,
            Ingredients = recipe.Ingredients
                .Select(i => new IngredientDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit
                })
                .ToList()
        };

        return response;
    }
}
