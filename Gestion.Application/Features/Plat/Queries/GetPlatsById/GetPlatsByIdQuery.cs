using Gestion.Application.Features.Plats.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Gestion.Application.Features.Plats.Queries.GetPlatsById
{
    public record GetPlatsByIdQuery(Guid Id) : IRequest<PlatsReponse>;
}
