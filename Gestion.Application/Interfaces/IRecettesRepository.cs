using Gestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Interfaces
{
    public interface IRecettesRepository
    {
        Task<List<Recettes>> GetAllRecettesAsync ();
        Task<Recettes> GetByRecettesIdAsync (Guid id);
        Task AddRecettesAsync (Recettes recette);
        Task UpdateRecettesAsync (Recettes recette);
        Task DeleteRecettesAsync (Guid id);
    }
}
