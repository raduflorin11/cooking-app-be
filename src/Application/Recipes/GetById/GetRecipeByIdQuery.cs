using Application.Abstractions.Messaging;
using Application.Common.Recipes;

namespace Application.Recipes.GetById;

public sealed record GetRecipeByIdQuery(Guid RecipeId) : IQuery<RecipeResponse>;
