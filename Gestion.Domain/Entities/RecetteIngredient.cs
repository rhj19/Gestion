using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class RecetteIngredient
    {
        public Guid Id { get; private set; }
        public Guid RecetteId { get; private set; }
        public Recettes Recette { get; private set; } = null!;
        public Guid IngredientId { get; private set; }
        public Ingredients Ingredient { get; private set; }= null!;

        private RecetteIngredient() { }

        public RecetteIngredient(Guid id, Guid recetteId, Recettes recette, Guid ingredientId, Ingredients ingredient)
        {
            Id = id;
            RecetteId = recetteId;
            Recette = recette;
            IngredientId = ingredientId;
            Ingredient = ingredient;
        }
    }
}
