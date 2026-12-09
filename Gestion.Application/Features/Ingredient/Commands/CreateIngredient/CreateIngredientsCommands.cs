using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Commands.CreateIngredient
{
    public class CreateIngredientsCommands : IRequest<Guid>
    {
        public string Name { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public string Types { get; private set; } = string.Empty;

    }
}
