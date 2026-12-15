using Gestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Interfaces
{
    public interface IPlatsRepository
    {
        Task<List<Plats>> GetAllPlatsAsync (
            string? Name,
            string? SortBy,
            string? SortDirection);
        Task<Plats> GetPlatsIdAsync(Guid id);
        Task AddPlatsAsync (Plats plat);
        Task UpdatePlatsAsync (Plats plat);
        Task DeletePlatsAsync (Guid id);
    }
}
