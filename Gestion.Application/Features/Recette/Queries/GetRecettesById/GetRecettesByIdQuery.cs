using Gestion.Application.Features.Recettes.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Queries.GetRecettesById
{
    public record GetRecettesByIdQuery(Guid Id) : IRequest<RecettesReponse>;
}
