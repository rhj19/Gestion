using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Commands.CreatePlat
{
    public class CreatePlatCommandHandler(IPlatsRepository platsRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<CreatePlatsCommands, Guid>
    {
        public async Task<Guid> Handle(
            CreatePlatsCommands request , CancellationToken cancellationToken)
        {
            var plats = new Plats(Guid.NewGuid(), request.Name, request.Price, request.RecettesId, request.recettes);
            

            await platsRepository.AddPlatsAsync(plats);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return plats.Id;
        }
    }
}
