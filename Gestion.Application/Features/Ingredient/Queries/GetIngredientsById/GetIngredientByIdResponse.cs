using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredientsById
{
    public record GetIngredientByIdResponse(Guid Id, string Name, decimal Price, string Types);
}
