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
            builder.ToTable("Recettes");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Instructions)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(r => r.Ingredients)
                .IsRequired();
        }
    }
}
