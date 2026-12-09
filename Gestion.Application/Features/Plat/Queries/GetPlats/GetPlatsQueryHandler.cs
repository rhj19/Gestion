using Gestion.Application.Features.Plats.Responses;
using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Queries.GetPlats
{
    public class GetPlatsQueryHandler(IPlatsRepository platsRepository)
        : IRequestHandler<GetPlatsQuery, List<PlatsListReponse>>
    {
        public async Task<List<PlatsListReponse>> Handle(GetPlatsQuery request, CancellationToken cancellationToken)
        {
            var plats = await platsRepository.GetAllPlatsAsync();

            return plats.Select(p => new PlatsListReponse(
                p.Id,
                p.Name,
                p.Price
            )).ToList();
        }
    }
}
