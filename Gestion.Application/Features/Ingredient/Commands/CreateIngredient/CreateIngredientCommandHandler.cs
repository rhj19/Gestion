using Gestion.Application.Interfaces;
using Gestion.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.CreateIngredient
{
    public class CreateIngredientCommandHandler(IIngredientsRepository ingredientsRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<CreateIngredientsCommands, Guid>
    {
        public async Task<Guid> Handle(
            CreateIngredientsCommands request, CancellationToken cancellationToken)
        {
            var ingredient = new Ingredients(Guid.NewGuid(), request.Name, request.Price, request.Types);


            await ingredientsRepository.AddAsync(ingredient);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ingredient.Id;
        }
    }
}
