using Bookora.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.DTOs.Newsletter
{
    public class NewsletterResponseDto
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public DateTime SubscribedAt { get; set; }
    }
}

