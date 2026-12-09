using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Requests
{
    public record CreatePlatsRequest(string Name, decimal Price);
}
