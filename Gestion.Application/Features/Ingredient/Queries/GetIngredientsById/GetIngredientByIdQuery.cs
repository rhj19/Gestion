using Gestion.Application.Features.Ingredients.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredients.Queries.GetIngredientsById
{
    public class GetIngredientByIdQuery(Guid Id) : IRequest<IngredientsResponse>
    {
        public Guid Id { get; } = Id;
    }
}
