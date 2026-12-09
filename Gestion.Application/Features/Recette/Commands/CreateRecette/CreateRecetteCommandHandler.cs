using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Gestion.Application.Features.Recettes.Commands.CreateRecette
{
    public class CreateRecetteCommandHandler(IRecettesRepository recettesRepository)
        : IRequestHandler<CreateRecettesCommands, Guid>
    {
        public async Task<Guid> Handle(
            CreateRecettesCommands request , CancellationToken cancellationToken)
        {
            var recettes = new Recettes(request.Instructions)
            {
                Instructions = request.Instructions
            };

            await recettesRepository.AddRecettesAsync(recettes);

            return recettes.Id;
  
        }
    }
}
