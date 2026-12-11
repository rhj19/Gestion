using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Queries.GetRecettesById
{
    public class GetrecettesByIdQueryHandler(IRecettesRepository recettesRepository)
        : IRequestHandler<GetRecettesByIdQuery, GetRecetteByIdResponse>
    {
        public async Task<GetRecetteByIdResponse> Handle(GetRecettesByIdQuery request,  CancellationToken cancellationToken)
        {
            var recettes = await recettesRepository.GetByRecettesIdAsync(request.Id);

            if (recettes is null)
                return null;

            return new GetRecetteByIdResponse(
                recettes.Id,
                recettes.Instructions
            ); 
        }
    }
}
