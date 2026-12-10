using Gestion.Application.Features.Ingredient.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredientsById
{
    public class GetIngredientByIdQuery(Guid Id) : IRequest<IngredientsResponse>
    {
        public Guid Id { get; } = Id;
    }
}
