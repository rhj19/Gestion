using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class RecetteIngredient
    {
        public Guid RecettesId { get; private set; }
        public Recettes Recettes { get; private set; } = null!;
        public Guid IngredientId { get; private set; }
        public Ingredients Ingredients { get; private set; }= null!;

        private RecetteIngredient() { }

        public RecetteIngredient(Guid recettesId, Recettes recettes, Guid ingredientId, Ingredients ingredients)
        {
            RecettesId = recettesId;
            Recettes = recettes;
            IngredientId = ingredientId;
            Ingredients = ingredients;
        }
    }
}
