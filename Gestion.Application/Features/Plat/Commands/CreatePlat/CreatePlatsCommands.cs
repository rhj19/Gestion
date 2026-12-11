using MediatR;
using Gestion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Commands.CreatePlat
{
    public class CreatePlatsCommands : IRequest<Guid>
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public Guid RecettesId { get; set; }
        public required Recettes recettes { get; set; }
    }
}
