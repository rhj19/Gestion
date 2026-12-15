using Gestion.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.UpdateIngredient
{
    public class UpdateIngredientCommandHandler(IIngredientsRepository ingredientsRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<UpdateIngredientCommand, bool>
    {
        public async Task<bool> Handle(UpdateIngredientCommand request,  CancellationToken cancellationToken)
        {
            var ingredient = await ingredientsRepository.GetByIdAsync(request.Id);

            if(ingredient == null)
                return false;

            ingredient.Update(request.Id, request.Name, request.Price, request.Types);

            await ingredientsRepository.UpdateAsync(ingredient);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
