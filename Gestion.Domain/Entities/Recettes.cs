using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Gestion.Domain.Entities
{
    public class Recettes
    {
        public Guid Id { get; set; }
        public string Instructions { get; set; }
        public Ingredients Ingredients { get; set; }

        public Recettes (Guid id, string instructions, Ingredients ingredients)
        {
            if (string.IsNullOrWhiteSpace(instructions))
                throw new ArgumentNullException("Ajouter des instructions");

            Id = Guid.NewGuid();
            Instructions = instructions;
            Ingredients = ingredients;
        }
    }
}
