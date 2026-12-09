using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Commands.DeleteIngredient
{
    public class DeleteIngredientCommand(Guid Id) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
    }
}
