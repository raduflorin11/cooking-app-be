using Application.Abstractions.Messaging;
using Application.Common.Recipes;

namespace Application.Recipes.GetForUser;

public sealed record GetRecipesForUserIdQuery(Guid UserId) : IQuery<List<RecipeResponse>>;
