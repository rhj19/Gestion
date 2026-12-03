using Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Presistance.Configuration
{
    public class RecettesConfiguration : IEntityTypeConfiguration<Recettes>
    {
        public void Configure(EntityTypeBuilder<Recettes> builder)
        {
            builder.ToTable("Recette");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Instructions)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(r => r.Ingredients)
                .IsRequired();

            builder.HasMany(r => r.RecetteIngredients)
                .WithOne(ri => ri.Recettes)
                .HasForeignKey(ri => ri.Recettes)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.plats)
                .WithOne(p => p.Recettes)
                .HasForeignKey(p  => p.RecettesId)
                .OnDelete(DeleteBehavior.Cascade);
           
        }
    }
}
