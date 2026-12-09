using Gestion.Application.Features.Ingredients.Responses;
using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Queries.GetIngredientsById
{
    internal class GetIngredientByIdQueryHandler(IIngredientsRepository ingredientsRepository)
        : IRequestHandler<GetIngredientByIdQuery, IngredientsResponse>
    {
        public async Task<IngredientsResponse> Handle(GetIngredientByIdQuery request, CancellationToken cancellationToken)
        {
            var ingredient = await ingredientsRepository.GetByIdAsync(request.Id);

            if (ingredient is null)
                return null;

            return new IngredientsResponse(
                ingredient.Id,
                ingredient.Name,
                ingredient.Price,
                ingredient.Types
            );
        }
    }
}
