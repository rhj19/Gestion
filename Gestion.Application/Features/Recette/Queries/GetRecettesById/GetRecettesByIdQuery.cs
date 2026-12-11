using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Recette.Queries.GetRecettesById
{
    public record GetRecettesByIdQuery(Guid Id) : IRequest<GetRecetteByIdResponse>;
}
