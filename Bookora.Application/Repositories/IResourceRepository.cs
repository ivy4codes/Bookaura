using Bookora.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Bookora.Application.Repositories;

    public interface IResourceRepository
    {
        Task<IEnumerable<Resource>> GetAllAsync();

        Task<Resource?> GetByIdAsync(Guid id);

        Task<Resource> AddAsync(Resource resource);

        Task UpdateAsync(Resource resource);

        Task DeleteAsync(Resource resource);
        Task<IEnumerable<Resource>> GetByCategoryAsync(Guid categoryId);

        Task<IEnumerable<Resource>> SearchAsync(string searchTerm);

        Task<IEnumerable<Resource>> GetFeaturedAsync();
    Task<IEnumerable<Resource>> GetLatestAsync();

}
