using Gestion.Application.Features.Plats.Responses;
using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Queries.GetPlatsById
{
    public class GetPlatsQueryByIdHandler(IPlatsRepository platsRepository)
        : IRequestHandler<GetPlatsByIdQuery, PlatsReponse>
    {
        public async Task<PlatsReponse> Handle(GetPlatsByIdQuery request, CancellationToken cancellationToken)
        {
            var plats = await platsRepository.GetPlatsIdAsync(request.Id);

            if (plats is null)
                return null;

            return new PlatsReponse(
                plats.Id,
                plats.Name,
                plats.Price
            );
        }
    }
}
