using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using Gestion.Infrastructure.Presistance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Persistence.Repositories
{
    public class IngredientsRepository(AppDbContext context) : IIngredientsRepository
    {
        public async Task<List<Ingredients>> GetAllAsync()
        {
            return await context.Ingredient.ToListAsync();
        }

        public async Task<Ingredients> GetByIdAsync(Guid id)
        {
            return await context.Ingredient.FindAsync(id);
        }

        public async Task DeleteAsync(Guid id) 
        {
            var ingredient = await context.Ingredient.FindAsync(id);
            if(ingredient != null)
            {
                context.Remove(ingredient);
                await context.SaveChangesAsync();
            }

        }

        public async Task AddAsync(Ingredients ingredient)
        {
            await context.Ingredient.AddAsync(ingredient);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Ingredients ingredient)
        {
            context.Ingredient.Update(ingredient);
            await context.SaveChangesAsync();
        }
    }
}
