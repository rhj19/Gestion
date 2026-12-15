using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredients
{
    public class GetIngredientQuery : IRequest<List<GetIngredientResponse>>
    {
        public string? Name { get; init; }
        public string? Types { get; init; }
        
        public string? SortBy { get; init; }
        public string? SortDirection { get; init; }

        public int PageNumber { get; init; } =1;
        public int PageSize { get; init; } = 3;
    }
}
