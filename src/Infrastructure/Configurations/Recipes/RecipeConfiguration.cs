using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Diagnostics.CodeAnalysis;

namespace Infrastructure.Configurations.Recipes;

[ExcludeFromCodeCoverage]
internal sealed class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.Instructions)
            .IsRequired();

        builder.Property(x => x.PreparationTime)
            .IsRequired();

        builder.Property(x => x.CookingTime)
            .IsRequired();

        builder.Property(x => x.Servings)
            .IsRequired();

        // Relationship with User entity
        builder.HasOne(r => r.CreatedByUser)
            .WithMany(u => u.Recipes)
            .HasForeignKey(r => r.CreatedByUserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationship with Ingredient entity
        builder.HasMany(r => r.Ingredients)
            .WithOne(i => i.Recipe)
            .HasForeignKey(i => i.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
