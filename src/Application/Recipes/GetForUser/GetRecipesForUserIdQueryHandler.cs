using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Common.Recipes;
using Application.Common.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Recipes.GetForUser;

internal sealed class GetRecipesForUserIdQueryHandler(IApplicationDbContext dbContext, IUserContext userContext) : IQueryHandler<GetRecipesForUserIdQuery, List<RecipeResponse>>
{
    public async Task<Result<List<RecipeResponse>>> Handle(GetRecipesForUserIdQuery query, CancellationToken cancellationToken)
    {
        var currentUserId = userContext.UserId;

        var user = await dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == query.UserId, cancellationToken);

        if (user is null)
        {
            return Result.Failure<List<RecipeResponse>>(UserErrors.NotFound(query.UserId));
        }

        if (currentUserId != query.UserId)
        {
            return Result.Failure<List<RecipeResponse>>(UserErrors.Unauthorized());
        }

        var recipes = await dbContext.Recipes
            .AsNoTracking()
            .Where(r => r.CreatedByUserId == query.UserId)
            .Select(r => new RecipeResponse
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Instructions = r.Instructions,
                Ingredients = r.Ingredients.Select(i => new IngredientDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit
                }).ToList(),
                PreparationTime = r.PreparationTime,
                CookingTime = r.CookingTime,
                Servings = r.Servings
            })
            .ToListAsync(cancellationToken);

        return recipes;
    }
}
