using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookora.Application.DTOs.Resource;

namespace Bookora.Application.Services
{
   public interface IResourceService
    {
        Task<IEnumerable<ResourceResponseDto>> GetAllAsync();

        Task<ResourceResponseDto?> GetByIdAsync(Guid id);

        Task<ResourceResponseDto> CreateAsync(CreateResourceDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateResourceDto dto);

        Task<bool> DeleteAsync(Guid id);
        
        Task<IEnumerable<ResourceResponseDto>> GetByCategoryAsync(Guid categoryId);

        Task<IEnumerable<ResourceResponseDto>> SearchAsync(string searchTerm);

        Task<IEnumerable<ResourceResponseDto>> GetFeaturedAsync();

        Task<IEnumerable<ResourceResponseDto>> GetLatestAsync();
    }
}

