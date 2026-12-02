using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class Plats
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
