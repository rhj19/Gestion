using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Responses
{
    public record PlatsReponse(Guid Id, string Name, decimal Price);
}
