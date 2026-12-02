using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion.Domain.Entities
{
    public class Recettes
    {
        public Guid Id { get; set; }
        public string Instructions { get; set; }
        public Ingredients Ingredients { get; set; }
    }
}
