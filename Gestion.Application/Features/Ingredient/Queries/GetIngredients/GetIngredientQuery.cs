using Gestion.Application.Features.Ingredient.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredients
{
    public class GetIngredientQuery : IRequest<List<IngredientListResponse>>;
}
