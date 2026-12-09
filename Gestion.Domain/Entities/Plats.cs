using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class Plats
    {
        public Guid Id { get; private set; }
        public Guid RecettesId { get; private set; }
        public string Name { get; private set; }=string.Empty;
        public decimal Price { get; private set; }
        public Recettes Recettes { get; private set; } = null!;

        private Plats() { }


        public Plats (Guid id, string name, decimal price, Guid recettesId, Recettes recettes)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException("Ajouter un nom");
            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Le prix doit être supérieur à 0");


            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            Recettes = recettes;
            RecettesId = recettesId;
        }

        public void Update(Guid id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price= price;
        }
    }
}
