using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using Gestion.Infrastructure.Presistance;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Infrastructure.Persistence.Repositories
{
    public class RecettesRepository : IRecettesRepository
    {
        private readonly AppDbContext _context;

        public RecettesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Recettes>> GetAllRecettesAsync()
        {
            return await _context.ToListAsync();
        }

        public async Task<Recettes> GetByRecettesIdAsync(Guid id)
        {

        }

        public async Task AddRecettesAsync(Recettes recettes)
        {

        }

        public async Task DeleteRecettesAsync(Guid id)
        {

        }

        public async Task UpdateRecettesAsync(Recettes recettes)
        {

        }

    }
}
