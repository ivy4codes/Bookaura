using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Domain.Entities
{
        public class Marquee
        {
            public Guid Id { get; set; }

            public string Title { get; set; } = string.Empty;

            public string ImageUrl { get; set; } = string.Empty;

            public int DisplayOrder { get; set; }

            public bool IsActive { get; set; } = true;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        }
 }

