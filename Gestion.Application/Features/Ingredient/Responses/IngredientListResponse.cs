using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Responses
{
    public record IngredientListResponse(Guid Id, string Name, decimal Price, string Types);
}
