using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Queries.GetRecettes
{
    public class GetRecettesQueryHandler (IRecettesRepository recettesRepository)
        : IRequestHandler<GetRecettesQuery, List<GetRecetteResponse>>
    {
        public async Task<List<GetRecetteResponse>> Handle(GetRecettesQuery request, CancellationToken cancellationToken)
        {
            var recettes = await recettesRepository.GetAllRecettesAsync();

            return recettes.Select(r => new GetRecetteResponse(
                r.Id,
                r.Instructions
            )).ToList();
        }
    }
}
