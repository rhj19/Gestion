using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Commands.UpdatePlat
{
    internal class UpdatePlatCommand(Guid Id, string Name, decimal Price) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
        public string Name { get; set; } = Name;
        public decimal Price { get; set; } = Price;
    }
}
