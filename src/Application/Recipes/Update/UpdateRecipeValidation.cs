using FluentValidation;

namespace Application.Recipes.Update;

internal sealed class UpdateRecipeValidation : AbstractValidator<UpdateRecipeCommand>
{
    public UpdateRecipeValidation()
    {
        RuleFor(x => x.Title)
            .MaximumLength(100).When(x => x.Title is not null)
            .WithMessage("Title must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).When(x => x.Description is not null)
            .WithMessage("Description must not exceed 1000 characters.");

        RuleFor(x => x.PreparationTime)
            .GreaterThan(TimeSpan.Zero).When(x => x.PreparationTime.HasValue)
            .WithMessage("Preparation time must be greater than zero.");

        RuleFor(x => x.CookingTime)
            .GreaterThanOrEqualTo(TimeSpan.Zero).When(x => x.CookingTime.HasValue)
            .WithMessage("Cooking time cannot be negative.");

        RuleFor(x => x.Servings)
            .GreaterThan(0).When(x => x.Servings.HasValue)
            .WithMessage("Servings must be greater than zero.");

        When(x => x.Ingredients is not null, () =>
        {
            RuleForEach(x => x.Ingredients).ChildRules(i =>
            {
                i.RuleFor(x => x.Name)
                    .NotEmpty().When(x => x.Id is null)
                    .WithMessage("Ingredient name is required for new ingredients.");

                i.RuleFor(x => x.Quantity)
                    .GreaterThan(0).When(x => x.Quantity.HasValue)
                    .WithMessage("Ingredient quantity must be greater than zero.");

                i.RuleFor(x => x.Unit)
                    .NotEmpty().When(x => x.Id is null)
                    .WithMessage("Ingredient unit is required for new ingredients.");
            });
        });
    }
}
