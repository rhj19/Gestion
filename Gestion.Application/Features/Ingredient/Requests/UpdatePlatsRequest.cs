using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Requests
{
    public record UpdatePlatsRequest(string Name, decimal Price, string Types);
}
