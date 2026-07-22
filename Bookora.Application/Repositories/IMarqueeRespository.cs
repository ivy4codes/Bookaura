using Bookora.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.Repositories
{
        public interface IMarqueeRepository
        {
            Task<Marquee> AddAsync(Marquee marquee);

            Task<IEnumerable<Marquee>> GetAllAsync();

            Task<Marquee?> GetByIdAsync(Guid id);

            Task UpdateAsync(Marquee marquee);

            Task DeleteAsync(Marquee marquee);
        }
    
}

