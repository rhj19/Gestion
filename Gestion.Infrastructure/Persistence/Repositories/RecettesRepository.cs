using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using Gestion.Infrastructure.Presistance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Persistence.Repositories
{
    public class RecettesRepository(AppDbContext context) : IRecettesRepository
    {

        public async Task<List<Recettes>> GetAllRecettesAsync()
        {
            return await context.Recette.ToListAsync();
        }

        public async Task<Recettes> GetByRecettesIdAsync(Guid id)
        {
            return await context.Recette.FindAsync(id);
        }

        public async Task AddRecettesAsync(Recettes recettes)
        {
            await context.Recette.AddAsync(recettes);
            await context.SaveChangesAsync();
        }

        public async Task DeleteRecettesAsync(Guid id)
        {
            var recette = await context.Recette.FindAsync(id);
            if(recette != null)
            {
                context.Recette.Remove(recette);
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateRecettesAsync(Recettes recettes)
        {

        }

    }
}
