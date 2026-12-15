using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Commands.UpdateRecette
{
    public class UpdateRecetteCommandHandler(IRecettesRepository recettesRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateRecetteCommand, bool>
    {
        public async Task<bool> Handle(UpdateRecetteCommand request, CancellationToken cancellationToken)
        {
            var recettes = await recettesRepository.GetByRecettesIdAsync(request.Id);

            if(recettes == null)
                return false;

            recettes.Update(request.Id, request.Instructions);

            await recettesRepository.UpdateRecettesAsync(recettes);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
