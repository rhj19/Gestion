using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Gestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gestion.Infrastructure.Presistance
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }
        public DbSet<Ingredients> Ingredient => Set<Ingredients>();
        public DbSet<Plats> Plat => Set<Plats>();
        public DbSet<Recettes> Recette => Set<Recettes>();
        public DbSet<RecetteIngredient> RecetteIngredients => Set<RecetteIngredient>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly
            );
        }
    }
}
