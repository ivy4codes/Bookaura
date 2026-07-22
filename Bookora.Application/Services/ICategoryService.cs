using Bookora.Application.DTOs.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();

        Task<CategoryResponseDto?> GetByIdAsync(Guid id);

        Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto);

        Task<bool> UpdateAsync(Guid id, UpdateCategoryDto dto);

        Task<bool> DeleteAsync(Guid id);
    }
}

