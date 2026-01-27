namespace CookingApp.Core.Exceptions
{
    public sealed class RecipeNotFoundException : DomainException
    {
        public RecipeNotFoundException() : base("Recipe not found") { }

        public RecipeNotFoundException(Guid recipeId)
            : base($"Recipe with ID '{recipeId}' was not found.")
        {
        }
    }
}
