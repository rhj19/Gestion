using Gestion.Application.Features.Recette.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Queries.GetRecettesById
{
    public record GetRecettesByIdQuery(Guid Id) : IRequest<RecettesReponse>;
}
