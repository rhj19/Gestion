using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Responses
{
    public record RecettesListResponse(Guid Id, string Instructions);
}
