using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Commands.DeleteRecette
{
    public class DeleteRecetteCommandeHandler(IRecettesRepository recettesRepository)
        : IRequestHandler<DeleteRecetteCommande, bool>
    {
        public async Task<bool> Handle(DeleteRecetteCommande request , CancellationToken cancellationToken)
        {
            var recettes = await recettesRepository.GetByRecettesIdAsync(request.Id);

            if(recettes == null)
                return false;
            return true;
        }
    }
}
