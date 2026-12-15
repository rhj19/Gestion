using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Queries.GetPlats
{
    public class GetPlatsQueryHandler(IPlatsRepository platsRepository)
        : IRequestHandler<GetPlatsQuery, List<GetPlatResponse>>
    {
        public async Task<List<GetPlatResponse>> Handle(GetPlatsQuery request, CancellationToken cancellationToken)
        {
            var plats = await platsRepository.GetAllPlatsAsync(
                request.Name,
                request.SortBy,
                request.SortDirection);

            return plats.Select(p => new GetPlatResponse(
                p.Id,
                p.Name,
                p.Price
            )).ToList();
        }
    }
}
