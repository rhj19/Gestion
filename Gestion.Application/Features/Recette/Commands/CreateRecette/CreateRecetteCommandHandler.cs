using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Gestion.Application.Features.Recette.Commands.CreateRecette
{
    public class CreateRecetteCommandHandler(IRecettesRepository recettesRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<CreateRecettesCommands, Guid>
    {
        public async Task<Guid> Handle(
            CreateRecettesCommands request , CancellationToken cancellationToken)
        {
            var recettes = new Recettes(Guid.NewGuid(), request.Instructions);
           

            await recettesRepository.AddRecettesAsync(recettes);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return recettes.Id;
  
        }
    }
}
