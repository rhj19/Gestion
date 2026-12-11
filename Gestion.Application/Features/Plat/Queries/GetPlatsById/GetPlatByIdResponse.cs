using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Queries.GetPlatsById
{
    public record GetPlatByIdResponse(Guid Id, String Name, decimal Price);

}
