using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Commands.UpdateRecette
{
    public class UpdateRecetteCommand(Guid Id,string Instructions) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
        public string Instructions { get; set; } = Instructions;
    }
}
