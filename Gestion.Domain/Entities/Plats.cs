using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class Plats
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }


        public Plats (Guid id, string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException("Ajouter un nom");
            if (price <= 0)
                throw new ArgumentOutOfRangeException(nameof(price), "Le prix doit être supérieur à 0");


            Id = Guid.NewGuid();
            Name = name;
            Price = price;
        }
    }
}
