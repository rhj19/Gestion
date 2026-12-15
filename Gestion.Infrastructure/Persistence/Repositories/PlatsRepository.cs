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
        public async Task<List<Plats>> GetAllPlatsAsync(
            string? Name,
            string? SortBy,
            string? SortDirection)
        {
            IQueryable<Plats> query = context.Plat.AsNoTracking();

            bool descending = SortDirection?.ToLower() == "desc";

            if (!string.IsNullOrWhiteSpace(Name))
            {
                query = query.Where(p => p.Name.Contains(Name));
            }

            if(SortBy?.ToLower() == Name)
            {
                query = descending
                    ? query.OrderByDescending(p => p.Name)
                    : query.OrderBy(p => p.Name);
            }

            return await query.ToListAsync();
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
            }
        }

        public async Task AddPlatsAsync(Plats plat)
        {
            await context.Plat.AddAsync(plat);
        }

        public async Task UpdatePlatsAsync(Plats plat)
        {
            context.Plat.Update(plat);
        }
    }
}
