using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Commands.DeletePlat
{
    public class DeletePlatCommandHandler(IPlatsRepository platsRepository)
        : IRequestHandler<DeletePlatCommand, bool>
    {
        public async Task<bool> Handle (DeletePlatCommand request,  CancellationToken cancellationToken)
        {
            var plats = await platsRepository.GetPlatsIdAsync(request.Id);

            if(plats == null)
                return false;

            return true;
        }
    }
}
