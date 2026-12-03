using Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Presistance.Configuration
{
    public class PlatsConfiguration : IEntityTypeConfiguration<Plats>
    {
        public void Configure(EntityTypeBuilder<Plats> builder)
        {
            builder.ToTable("Plat");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(p => p.Price)
                .IsRequired();

            builder.HasOne(p => p.Recettes)
                .WithMany(r => r.plats)
                .HasForeignKey(p => p.RecettesId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
