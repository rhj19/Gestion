using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Commands.DeleteRecette
{
    public record DeleteRecetteResponse(Guid Id, string Instructions);
}
