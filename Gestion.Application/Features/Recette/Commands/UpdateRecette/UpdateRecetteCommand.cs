using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Commands.UpdateRecette
{
    public class UpdateRecetteCommand : IRequest<bool>
    {
        public Guid Id { get; set; } 
        public required string Instructions { get; set; } 
    }
}
