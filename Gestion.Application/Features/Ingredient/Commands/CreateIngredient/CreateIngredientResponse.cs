using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.CreateIngredient
{
    public record CreateIngredientResponse(Guid Id, string Name, decimal Price, string Types);
 
}
