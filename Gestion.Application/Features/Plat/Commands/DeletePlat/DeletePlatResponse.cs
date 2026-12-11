using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Commands.DeletePlat
{
    public record DeletePlatResponse(Guid Id, String Name, decimal Price);
}
