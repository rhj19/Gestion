using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Commands.UpdateIngredient
{
    public class UpdateIngredientCommand(Guid Id, String Name, decimal Price, string Types) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
        public String Name { get; set; } = Name;
        public decimal Price { get; set; } = Price;
        public string Types { get; set; } = Types;
    }
}
