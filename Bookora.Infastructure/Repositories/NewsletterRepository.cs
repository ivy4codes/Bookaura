using Bookora.Application.Repositories;
using Bookora.Domain.Entities;
using Bookora.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Bookora.Infrastructure.Repositories


{
    public class NewsletterRepository : INewsletterRepository
    {
        private readonly BookoraDbContext _context;

        public NewsletterRepository(BookoraDbContext context)
        {
            _context = context;
        }

        public async Task<NewsletterSubscription> AddAsync(NewsletterSubscription subscription)
        {
            await _context.NewsletterSubscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();

            return subscription;
        }

        public async Task<bool> ExistsAsync(string email)
        {
            return await _context.NewsletterSubscriptions
                .AnyAsync(n => n.Email == email);
        }
    }
}






