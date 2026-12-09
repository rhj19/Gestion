using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Responses
{
    public record RecettesListResponse(Guid Id, string Instructions);
}
