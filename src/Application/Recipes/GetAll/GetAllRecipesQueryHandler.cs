using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Common.Recipes;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Recipes.GetAll;

internal sealed class GetAllRecipesQueryHandler(IApplicationDbContext dbContext) : IQueryHandler<GetAllRecipesQuery, List<RecipeResponse>>
{
    public async Task<Result<List<RecipeResponse>>> Handle(GetAllRecipesQuery query, CancellationToken cancellationToken)
    {
        var recipeEntites = await dbContext.Recipes
            .AsNoTracking()
            .Include(r => r.Ingredients)
            .ToListAsync(cancellationToken);

        var response = recipeEntites
            .Select(r => new RecipeResponse
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Instructions = r.Instructions,
                Ingredients = r.Ingredients
                    .Select(i => new IngredientDto
                    {
                        Id = i.Id,
                        Name = i.Name,
                        Quantity = i.Quantity,
                        Unit = i.Unit
                    })
                    .ToList(),
                PreparationTime = r.PreparationTime,
                CookingTime = r.CookingTime,
                Servings = r.Servings
            })
            .ToList();

        return response;
    }
}
