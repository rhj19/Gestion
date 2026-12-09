using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Commands.CreatePlat
{
    public class CreatePlatsCommands : IRequest<Guid>
    {
        public string Name { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
    }
}
