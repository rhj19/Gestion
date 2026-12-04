using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Gestion.Domain.Entities
{
    public class Recettes
    {
        public Guid Id { get; private set; }
        public string Instructions { get; private set; }= string.Empty;
        public List<RecetteIngredient> RecetteIngredients { get; private set; } = new List<RecetteIngredient>();
        public List<Plats> plats { get; private set; } = new List<Plats>();

        private Recettes() { }
        public Recettes (Guid id, string instructions)
        {
            if (string.IsNullOrWhiteSpace(instructions))
                throw new ArgumentNullException("Ajouter des instructions");


            Id = Guid.NewGuid();
            Instructions = instructions;
        }
    }
}
