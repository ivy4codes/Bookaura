using Bookora.Application.Repositories;
using Bookora.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Bookora.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Infrastructure.Repositories
{

        public class MarqueeRepository : IMarqueeRepository
        {
            private readonly BookoraDbContext _context;

            public MarqueeRepository(BookoraDbContext context)
            {
                _context = context;
            }

            public async Task<Marquee> AddAsync(Marquee marquee)
            {
                await _context.Marquees.AddAsync(marquee);
                await _context.SaveChangesAsync();

                return marquee;
            }

            public async Task<IEnumerable<Marquee>> GetAllAsync()
            {
                return await _context.Marquees
                    .OrderBy(m => m.DisplayOrder)
                    .ToListAsync();
            }

            public async Task<Marquee?> GetByIdAsync(Guid id)
            {
                return await _context.Marquees.FindAsync(id);
            }

            public async Task UpdateAsync(Marquee marquee)
            {
                _context.Marquees.Update(marquee);
                await _context.SaveChangesAsync();
            }

            public async Task DeleteAsync(Marquee marquee)
            {
                _context.Marquees.Remove(marquee);
                await _context.SaveChangesAsync();
            }
        }
    
}

