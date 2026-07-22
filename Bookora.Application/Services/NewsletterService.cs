using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookora.Application.DTOs.Newsletter;
using Bookora.Application.Repositories;
using Bookora.Domain.Entities;



namespace Bookora.Application.Services
{
    public class NewsletterService : INewsletterService
    {
        private readonly INewsletterRepository _newsletterRepository;

        public NewsletterService(INewsletterRepository newsletterRepository)
        {
            _newsletterRepository = newsletterRepository;
        }

        public async Task<NewsletterResponseDto> SubscribeAsync(SubscribeNewsletterDto dto)
        {
            var exists = await _newsletterRepository.ExistsAsync(dto.Email);

            if (exists)
            {
                throw new Exception("Email is already subscribed.");
            }

            var subscription = new NewsletterSubscription
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                SubscribedAt = DateTime.UtcNow
            };

            var created = await _newsletterRepository.AddAsync(subscription);

            return new NewsletterResponseDto
            {
                Id = created.Id,
                Email = created.Email,
                SubscribedAt = created.SubscribedAt
            };
        }
    }
}
    
