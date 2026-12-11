using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Commands.UpdateRecette
{
    public record UpdateRecetteResponse(Guid Id, string Instructions);
}
