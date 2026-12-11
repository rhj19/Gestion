using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Commands.CreatePlat
{
    public record CreatePlatResponse(Guid Id, String Name, decimal Price);
}
