using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.DeleteIngredient
{
    public record DeleteIngredientResponse(Guid Id, string Name, decimal Price, string Types);
}
