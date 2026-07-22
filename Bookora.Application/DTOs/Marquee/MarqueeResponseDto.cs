using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.DTOs.Marquee
{
        public class MarqueeResponseDto
        {
            public Guid Id { get; set; }

            public string Title { get; set; } = string.Empty;

            public string ImageUrl { get; set; } = string.Empty;

            public int DisplayOrder { get; set; }

            public bool IsActive { get; set; }
        }
    
}

