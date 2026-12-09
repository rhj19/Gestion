using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Commands.DeleteRecette
{
    public class DeleteRecetteCommande(Guid Id) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
    }
}
