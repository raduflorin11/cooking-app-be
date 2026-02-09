using Application.Abstractions.Authentication;
using Application.Abstractions.Authorization;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Authorization;
using Application.Common.Recipes;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Recipes.Delete;

internal sealed class DeleteRecipeCommandHandler(IApplicationDbContext context, IAuthorizationService authorizationService ): ICommandHandler<DeleteRecipeCommand>
{
    public async Task<Result> Handle(DeleteRecipeCommand command, CancellationToken cancellationToken)
    {
        var recipe = await context.Recipes
            .FirstOrDefaultAsync(r => r.Id == command.RecipeId, cancellationToken);

        if (recipe is null)
        {
            return Result.Failure(RecipeErrors.NotFound(command.RecipeId));
        }

        var authorizationResult = authorizationService.EnsureOwner(recipe.CreatedByUserId);

        if (authorizationResult.IsFailure)
        {
            return Result.Failure(AuthorizationErrors.Unauthorized());
        }

        context.Recipes.Remove(recipe);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
