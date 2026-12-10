using Gestion.Application.Features.Ingredient.Responses;
using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredients
{
    public class GetIngredientQueryHandler(IIngredientsRepository ingredientsRepository)
        : IRequestHandler<GetIngredientQuery, List<IngredientListResponse>>
    {
        public async Task<List<IngredientListResponse>> Handle(GetIngredientQuery request, CancellationToken cancellationToken)
        {
            var ingredient = await ingredientsRepository.GetAllAsync();

            return ingredient.Select(i => new IngredientListResponse(
                i.Id,
                i.Name,
                i.Price,
                i.Types
            )).ToList();
        }
    }
}
