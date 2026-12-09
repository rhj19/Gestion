using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class Ingredients
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }=string.Empty;
        public decimal Price { get; private set; }
        public string Types { get; private set; }= string.Empty;
        public List<RecetteIngredient> RecetteIngredients { get; private set; } = new List<RecetteIngredient>();

        private Ingredients() { }
        public Ingredients(Guid id, string name, decimal price, string types)
        {
            if(string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentNullException("Ajouter un nom");
            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Le prix doit être supérieur à 0");
            if (string.IsNullOrWhiteSpace(types))
                throw new ArgumentNullException("Ajouter un types");


            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            Types = types;
        }

        public void Update(Guid id, string name, decimal price, string types)
        {
            Id = id; 
            Name = name; 
            Price = price; 
            Types = types;
        }
    }
}
