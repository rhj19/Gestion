using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Queries.GetRecettes
{
    public record GetRecetteResponse(Guid Id, string Instructions);

}
