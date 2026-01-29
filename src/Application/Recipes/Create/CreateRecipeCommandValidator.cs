using FluentValidation;

namespace Application.Recipes.Create;

internal sealed class CreateRecipeCommandValidator : AbstractValidator<CreateRecipeCommand>
{
    public CreateRecipeCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");
        RuleFor(x => x.Instructions)
            .NotEmpty().WithMessage("At least one instruction is required.");
        RuleFor(x => x.PreparationTime)
            .GreaterThan(TimeSpan.Zero).WithMessage("Preparation time must be greater than zero.");
        RuleFor(x => x.CookingTime)
            .GreaterThanOrEqualTo(TimeSpan.Zero).WithMessage("Cooking time cannot be negative.");
        RuleFor(x => x.Servings)
            .GreaterThan(0).WithMessage("Servings must be greater than zero.");
        RuleFor(x => x.Ingredients)
            .NotEmpty().WithMessage("At least one ingredient is required.");
        RuleForEach(x => x.Ingredients).ChildRules(i =>
        {
            i.RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ingredient name is required.")
                .MaximumLength(100).WithMessage("Ingredient name must not exceed 100 characters.");
            i.RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Ingredient quantity must be greater than zero.");
            i.RuleFor(x => x.Unit)
                .NotEmpty().WithMessage("Ingredient unit is required.")
                .MaximumLength(50).WithMessage("Ingredient unit must not exceed 50 characters.");
        });
    }
}
