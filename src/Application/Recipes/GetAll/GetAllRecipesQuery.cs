using Application.Abstractions.Messaging;
using Application.Common.Recipes;

namespace Application.Recipes.GetAll;

public sealed record GetAllRecipesQuery(): IQuery<List<RecipeResponse>>;