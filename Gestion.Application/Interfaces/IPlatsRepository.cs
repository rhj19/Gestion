using Gestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Interfaces
{
    public interface IPlatsRepository
    {
        Task<List<Plats>> GetAllAsync ();
        Task<Plats> GetByIdAsync(Guid id);
        Task AddAsync (Plats plat);
        Task UpdateAsync (Plats plat);
        Task DeleteAsync (Guid id);
    }
}
