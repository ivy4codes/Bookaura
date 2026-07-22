using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookora.Application.Repositories;
using Bookora.Domain.Entities;
using Bookora.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Bookora.Infrastructure.Repositories
{
    public class ResourceRepository : IResourceRepository
    {
        private readonly BookoraDbContext _context;

        public ResourceRepository(BookoraDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Resource>> GetAllAsync()
        {
            return await _context.Resources.ToListAsync();
        }

        public async Task<Resource?> GetByIdAsync(Guid id)
        {
            return await _context.Resources.FindAsync(id);
        }

        public async Task<Resource> AddAsync(Resource resource)
        {
            await _context.Resources.AddAsync(resource);
            await _context.SaveChangesAsync();

            return resource;
        }

        public async Task UpdateAsync(Resource resource)
        {
            _context.Resources.Update(resource);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Resource resource)
        {
            _context.Resources.Remove(resource);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Resource>> GetByCategoryAsync(Guid categoryId)
        {
            return await _context.Resources
                .Where(r => r.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Resource>> SearchAsync(string searchTerm)
        {
            return await _context.Resources
                .Where(r =>
                    r.Name.Contains(searchTerm) ||
                    r.Location.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<IEnumerable<Resource>> GetFeaturedAsync()
        {
            return await _context.Resources
                .Where(r => r.IsAvailable)
                .Take(6)
                .ToListAsync();

        }
        public async Task<IEnumerable<Resource>> GetLatestAsync()
        {
            return await _context.Resources
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .ToListAsync();
        }
    }
}

