using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.CreateIngredient
{
    public class CreateIngredientsCommands : IRequest<Guid>
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Types { get; set; } = string.Empty;

    }
}
