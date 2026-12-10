using Gestion.Application.Features.Plat.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Queries.GetPlats
{
    public record GetPlatsQuery : IRequest<List<PlatsListReponse>>;
}
