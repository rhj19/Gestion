using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Commands.CreateRecette
{
    public class CreateRecettesCommands : IRequest<Guid>
    {
        public string Instructions { get; set; } = string.Empty;
    }
}
