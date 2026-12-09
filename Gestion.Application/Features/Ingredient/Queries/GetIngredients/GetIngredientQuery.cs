using Gestion.Application.Features.Ingredients.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Queries.GetIngredients
{
    public class GetIngredientQuery : IRequest<List<IngredientListResponse>>;
}
