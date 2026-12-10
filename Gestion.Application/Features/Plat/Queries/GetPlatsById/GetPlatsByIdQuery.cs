using Gestion.Application.Features.Plat.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Gestion.Application.Features.Plat.Queries.GetPlatsById
{
    public record GetPlatsByIdQuery(Guid Id) : IRequest<PlatsReponse>;
}
