using Gestion.Application.Features.Recettes.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recettes.Queries.GetRecettes
{
    public record GetRecettesQuery : IRequest<List<RecettesListResponse>>;
}
