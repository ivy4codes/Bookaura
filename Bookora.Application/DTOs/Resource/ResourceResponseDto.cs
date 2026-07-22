using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.DTOs.Resource
{
    public class ResourceResponseDto
    {
        public Guid Id { get; set; }

        public Guid CategoryId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Capacity { get; set; }

        public string Location { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }
    }
}

