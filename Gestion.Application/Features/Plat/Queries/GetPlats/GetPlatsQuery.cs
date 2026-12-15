using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Plat.Queries.GetPlats
{
    public record GetPlatsQuery : IRequest<List<GetPlatResponse>>
    {
        public string? Name { get; init; }

        public string? SortBy { get; init; }
        public string? SortDirection { get; init; }
    }
}
