using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class RecetteIngredient
    {
        public Guid RecetesId { get; private set; }
        public Recettes Recettes { get; private set; } = null!;
        public Guid IngredientId { get; private set; }
        public Ingredients Ingredients { get; private set; }= null!;

        private RecetteIngredient() { }

        public RecetteIngredient(Guid reccetesId, Recettes recettes, Guid ingredientId, Ingredients ingredients)
        {
            RecetesId = reccetesId;
            Recettes = recettes;
            IngredientId = ingredientId;
            Ingredients = ingredients;
        }
    }
}
