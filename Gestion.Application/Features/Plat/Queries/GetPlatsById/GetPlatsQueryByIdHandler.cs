using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Queries.GetPlatsById
{
    public class GetPlatsQueryByIdHandler(IPlatsRepository platsRepository)
        : IRequestHandler<GetPlatsByIdQuery, GetPlatByIdResponse>
    {
        public async Task<GetPlatByIdResponse> Handle(GetPlatsByIdQuery request, CancellationToken cancellationToken)
        {
            var plats = await platsRepository.GetPlatsIdAsync(request.Id);

            if (plats is null)
                return null;

            return new GetPlatByIdResponse(
                plats.Id,
                plats.Name,
                plats.Price
            );
        }
    }
}
