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
        public async Task<List<Ingredients>> GetAllAsync(
            string? Name,
            string? Types,
            string? SortBy,
            string? SortDirection,
            int PageNumber,
            int PageSize)
        {
            IQueryable<Ingredients> query = context.Ingredient.AsNoTracking();

            bool descending = SortDirection?.ToLower() == "desc";

            if (!string.IsNullOrWhiteSpace(Name))
            {
                query = query.Where(i => i.Name.Contains(Name));
            }

            if(!string.IsNullOrWhiteSpace(Types))
            {
                query = query.Where(i => i.Types == Types);
            }

            switch(SortBy?.ToLower())
            {
                case "name":
                    query = descending
                        ? query.OrderByDescending(i => i.Name)
                        : query.OrderBy(i => i.Name);
                    break;

                case "price":
                    query = descending
                        ? query.OrderByDescending(i => i.Price)
                        : query.OrderBy(i => i.Price);
                    break;

                case "types":
                    query = descending
                        ? query.OrderByDescending(i => i.Types)
                        : query.OrderBy(i => i.Types);
                    break;
            }

            int skip = (PageNumber - 1)* PageSize;

            query = query
                .Skip(skip)
                .Take(PageSize);

            return await query.ToListAsync();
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
            }

        }

        public async Task AddAsync(Ingredients ingredient)
        {
            await context.Ingredient.AddAsync(ingredient);
        }

        public async Task UpdateAsync(Ingredients ingredient)
        {
            context.Ingredient.Update(ingredient);
        }
    }
}
