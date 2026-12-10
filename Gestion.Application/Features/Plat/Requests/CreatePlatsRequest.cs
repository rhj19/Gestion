using System;
using System.Collections.Generic;
using System.Text;
using Gestion.Domain.Entities;

namespace Gestion.Application.Features.Plat.Requests
{
    public record CreatePlatsRequest(string Name, decimal Price, Guid RecettesId, Recettes recettes);
}
