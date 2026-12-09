using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Commands.CreatePlat
{
    public class CreatePlatCommandHandler(IPlatsRepository platsRepository)
        : IRequestHandler<CreatePlatsCommands, Guid>
    {
        public async Task<Guid> Handle(
            CreatePlatsCommands request , CancellationToken cancellationToken)
        {
            var plats = new Plats(request.Name, request.Price)
            {
                Name = request.Name,
                Price = request.Price
            };

            await platsRepository.AddPlatsAsync(plats);

            return plats.Id;
        }
    }
}
