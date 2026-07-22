using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookora.Application.DTOs.Newsletter;

namespace Bookora.Application.Services
{
    public interface INewsletterService
    {
        Task<NewsletterResponseDto> SubscribeAsync(SubscribeNewsletterDto dto);
    }
}


