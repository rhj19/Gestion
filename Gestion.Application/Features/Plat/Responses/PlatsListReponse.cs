using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Responses
{
    public record PlatsListReponse(Guid Id, String Name, decimal Price);
}
