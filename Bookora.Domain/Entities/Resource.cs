using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Domain.Entities
{
    public class Resource
    {
        public Guid Id { get; set; }

        public Guid CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Capacity { get; set; }

        public string Location { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
    }
}

  