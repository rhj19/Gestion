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

        }
    }
}
