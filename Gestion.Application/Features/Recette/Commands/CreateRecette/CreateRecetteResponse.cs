using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Commands.CreateRecette
{
    public record CreateRecetteResponse(Guid Id, string Instructions);
}
