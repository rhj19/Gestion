using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Queries.GetPlats
{
    public record GetPlatResponse(Guid Id, String Name, decimal Price);
}
