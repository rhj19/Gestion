using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using Gestion.Infrastructure.Presistance;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Persistence.Repositories
{
    public class PlatsRepository(AppDbContext context) : IPlatsRepository
    {
        public async Task<List<Plats>> GetAllPlatsAsync()
        {
            return await context.Plat.ToListAsync();
        }

        public async Task<Plats> GetPlatsIdAsync(Guid id)
        {
            return await context.Plat.FindAsync(id);
        }

        public async Task DeletePlatsAsync(Guid id)
        {
            var recettes = await context.Plat.FindAsync(id);

            if(recettes != null)
            {
                context.Remove(recettes);
                await context.SaveChangesAsync();
            }
        }

        public async Task AddPlatsAsync(Plats plat)
        {
            await context.Plat.AddAsync(plat);
            await context.SaveChangesAsync();
        }

        public async Task UpdatePlatsAsync(Plats plat)
        {
            context.Plat.Update(plat);
            await  context.SaveChangesAsync();
        }
    }
}
