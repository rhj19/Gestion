using Gestion.Application.Features.Ingredient.Commands.CreateIngredient;
using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.DeleteIngredient
{
    public class DeleteIngredientCommandHandler(IIngredientsRepository ingredientsRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeleteIngredientCommand, bool>
    {
        public async Task<bool> Handle(DeleteIngredientCommand request,  CancellationToken cancellationToken)
        {
            var ingredient = await ingredientsRepository.GetByIdAsync(request.Id);

            if( ingredient == null )
                return false;

            await ingredientsRepository.DeleteAsync(request.Id);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
