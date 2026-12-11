using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.UpdateIngredient
{
    public record UpdateIngredientResponse(Guid Id, string Name, decimal Price, string Types);
}
