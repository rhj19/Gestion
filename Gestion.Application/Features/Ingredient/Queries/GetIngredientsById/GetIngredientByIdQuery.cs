using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Application.Features.Ingredient.Queries.GetIngredientsById
{
    public class GetIngredientByIdQuery(Guid Id) : IRequest<GetIngredientByIdResponse>
    {
        public Guid Id { get; } = Id;
    }
}
