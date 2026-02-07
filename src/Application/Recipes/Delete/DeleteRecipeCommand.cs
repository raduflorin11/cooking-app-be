using Application.Abstractions.Messaging;
using SharedKernel;

namespace Application.Recipes.Delete;

public sealed record DeleteRecipeCommand(Guid RecipeId) : ICommand;