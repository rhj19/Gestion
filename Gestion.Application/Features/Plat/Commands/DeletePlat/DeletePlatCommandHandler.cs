using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Commands.DeletePlat
{
    public class DeletePlatCommandHandler(IPlatsRepository platsRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeletePlatCommand, bool>
    {
        public async Task<bool> Handle (DeletePlatCommand request,  CancellationToken cancellationToken)
        {
            var plats = await platsRepository.GetPlatsIdAsync(request.Id);

            if(plats == null)
                return false;

            await platsRepository.DeletePlatsAsync(request.Id);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
