using Gestion.Application.Features.Recettes.Responses;
using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Queries.GetRecettes
{
    public class GetRecettesQueryHandler (IRecettesRepository recettesRepository)
        : IRequestHandler<GetRecettesQuery, List<RecettesListResponse>>
    {
        public async Task<List<RecettesListResponse>> Handle(GetRecettesQuery request, CancellationToken cancellationToken)
        {
            var recettes = await recettesRepository.GetAllRecettesAsync();

            return recettes.Select(r => new RecettesListResponse(
                r.Id,
                r.Instructions
            )).ToList();
        }
    }
}
