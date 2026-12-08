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
            return await context.ToListAsync();
        }

        public async Task<Plats> GetPlatsIdAsync(Guid id)
        {
            return await context.FindAsync(id);
        }

        public async Task DeletePlatsAsync(Guid id)
        {

        }

        public async Task AddPlatsAsync(Plats plat)
        {

        }

        public async Task UpdatePlatsAsync(Plats plat)
        {

        }
    }
}
