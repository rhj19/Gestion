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
            Id = Guid.NewGuid();
            Name = name;
            Price = price;
        }
    }
}
