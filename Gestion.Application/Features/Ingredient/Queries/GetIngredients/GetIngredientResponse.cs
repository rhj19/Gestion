using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredients
{
    public record GetIngredientResponse(Guid Id, string Name, decimal Price, string Types);

}
