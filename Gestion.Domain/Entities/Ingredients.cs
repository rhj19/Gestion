using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class Ingredients
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Types { get; set; }

        public Ingredients(Guid id, string name, decimal price, string types)
        {
            if(string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentNullException("Ajouter un nom");
            if (string.IsNullOrWhiteSpace(types))
                throw new ArgumentNullException("Ajouter un types");
            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            Types = types;
        }
    }
}
