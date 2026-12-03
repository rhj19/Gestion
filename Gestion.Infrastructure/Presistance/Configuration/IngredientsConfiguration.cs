using Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Presistance.Configuration
{
    public class IngredientsConfiguration: IEntityTypeConfiguration<Ingredients>
    {
        public void Configure(EntityTypeBuilder<Ingredients> builder)
        {
            builder.ToTable("Ingredient");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Name)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(i => i.Price)
                .IsRequired();

            builder.Property(i => i.Types)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasMany(i => i.RecetteIngredients)
                .WithOne(ri => ri.Ingredients)
                .HasForeignKey(ri => ri.IngredientId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
