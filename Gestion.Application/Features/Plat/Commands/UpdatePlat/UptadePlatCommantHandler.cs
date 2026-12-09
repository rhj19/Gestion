using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Commands.UpdatePlat
{
    internal class UptadePlatCommantHandler(IPlatsRepository platsRepository)
        : IRequestHandler<UpdatePlatCommand, bool>
    {
        public async Task<bool> Handle(UpdatePlatCommand request, CancellationToken cancellationToken)
        {
            var plats = await platsRepository.GetPlatsIdAsync(request.Id);

            if(plats == null) 
                return false;

            plats.Update(request.Id, request.Name, request.Price);

            await platsRepository.UpdatePlatsAsync(plats);

            return true;
        }
    }
}
