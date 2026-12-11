using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Queries.GetRecettesById
{
    public record GetRecetteByIdResponse(Guid Id, string Instructions);
}
