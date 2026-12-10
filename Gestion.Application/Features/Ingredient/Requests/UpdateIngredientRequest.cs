using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Requests
{
    public record UpdateIngredientRequest(string Name, decimal Price, string Types);
}
