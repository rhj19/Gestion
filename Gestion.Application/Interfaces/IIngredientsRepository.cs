using Gestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Interfaces
{
    public interface IIngredientsRepository
    {
        Task<List<Ingredients>> GetAllAsync();
        Task<Ingredients> GetByIdAsync(Guid id);
        Task AddAsync (Ingredients ingredient);
        Task UpdateAsync (Ingredients ingredient);
        Task DeleteAsync (Guid id);
    }
}
