using Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Presistance.Configuration
{
    public class RecetteIngredientConfiguration : IEntityTypeConfiguration<RecetteIngredient>
    {
        public void Configure(EntityTypeBuilder<RecetteIngredient> builder)
        {
            builder.ToTable("RecetteIngredients");

            builder.HasOne(ri => ri.Recettes)
                .WithMany(r => r.RecetteIngredients)
                .HasForeignKey(ri => ri.Recettes)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ri => ri.Ingredients)
                .WithMany(i => i.RecetteIngredients)
                .HasForeignKey(i => i.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
                
        }
    }
}
