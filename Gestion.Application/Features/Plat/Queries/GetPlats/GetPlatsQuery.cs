using Gestion.Application.Features.Plats.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Queries.GetPlats
{
    public record GetPlatsQuery : IRequest<List<PlatsListReponse>>;
}
