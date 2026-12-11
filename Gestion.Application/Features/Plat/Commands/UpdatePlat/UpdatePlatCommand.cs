using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Commands.UpdatePlat
{
    public class UpdatePlatCommand : IRequest<bool>
    {
        public Guid Id { get; set; } 
        public required string Name { get; set; } 
        public decimal Price { get; set; } 
    }
}
