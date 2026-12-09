using Gestion.Application.Features.Recettes.Responses;
using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Queries.GetRecettesById
{
    public class GetrecettesByIdQueryHandler(IRecettesRepository recettesRepository)
        : IRequestHandler<GetRecettesByIdQuery, RecettesReponse>
    {
        public async Task<RecettesReponse> Handle(GetRecettesByIdQuery request,  CancellationToken cancellationToken)
        {
            var recettes = await recettesRepository.GetByRecettesIdAsync(request.Id);

            if (recettes is null)
                return null;

            return new RecettesReponse(
                recettes.Id,
                recettes.Instructions
            ); 
        }
    }
}
