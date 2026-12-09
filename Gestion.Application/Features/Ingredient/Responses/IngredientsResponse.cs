using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Responses
{
    public record IngredientsResponse(Guid Id, string Name, decimal Price, string Types);
}
