using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plats.Commands.DeletePlat
{
    public class DeletePlatCommand(Guid Id) : IRequest<bool>
    {
        public Guid Id { get; set; } = Id;
    }
}
