using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredients
{
    public class GetIngredientQueryHandler(IIngredientsRepository ingredientsRepository)
        : IRequestHandler<GetIngredientQuery, List<GetIngredientResponse>>
    {
        public async Task<List<GetIngredientResponse>> Handle(GetIngredientQuery request, CancellationToken cancellationToken)
        {
            var ingredient = await ingredientsRepository.GetAllAsync(
                request.Name,
                request.Types,
                request.SortBy,
                request.SortDirection,
                request.PageNumber,
                request.PageSize);

            return ingredient.Select(i => new GetIngredientResponse(
                i.Id,
                i.Name,
                i.Price,
                i.Types
            )).ToList();
        }
    }
}
