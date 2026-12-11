using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Commands.UpdateIngredient
{
    public class UpdateIngredientCommand : IRequest<bool>
    {
        public Guid Id { get; set; } 
        public required string Name { get; set; } 
        public decimal Price { get; set; } 
        public required string Types { get; set; } 
    }
}
