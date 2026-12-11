using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Commands.UpdatePlat
{
    public record UpdatePlatResponse(Guid Id, String Name, decimal Price);
}
