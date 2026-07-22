using Bookora.Application.DTOs.Resource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Bookora.Application.Repositories;
using Bookora.Domain.Entities;

namespace Bookora.Application.Services

{
   
        public class ResourceService : IResourceService
        {
            private readonly IResourceRepository _resourceRepository;

            public ResourceService(IResourceRepository resourceRepository)
            {
                _resourceRepository = resourceRepository;
            }

            public async Task<ResourceResponseDto> CreateAsync(CreateResourceDto dto)
            {
                var resource = new Resource
                {
                    Id = Guid.NewGuid(),
                    CategoryId = dto.CategoryId,
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    Capacity = dto.Capacity,
                    Location = dto.Location,
                    IsAvailable = dto.IsAvailable,
                    CreatedAt = DateTime.UtcNow
                };

                var createdResource = await _resourceRepository.AddAsync(resource);

                return new ResourceResponseDto
                {
                    Id = createdResource.Id,
                    CategoryId = createdResource.CategoryId,
                    Name = createdResource.Name,
                    Description = createdResource.Description,
                    Price = createdResource.Price,
                    Capacity = createdResource.Capacity,
                    Location = createdResource.Location,
                    IsAvailable = createdResource.IsAvailable
                };
            }

            public async Task<IEnumerable<ResourceResponseDto>> GetAllAsync()
        {
            var resources = await _resourceRepository.GetAllAsync();

            return resources.Select(r => new ResourceResponseDto
            {
                Id = r.Id,
                CategoryId = r.CategoryId,
                Name = r.Name,
                Description = r.Description,
                Price = r.Price,
                Capacity = r.Capacity,
                Location = r.Location,
                IsAvailable = r.IsAvailable
            });
        }
            

            public async Task<ResourceResponseDto?> GetByIdAsync(Guid id)
            {
        {
            var resource = await _resourceRepository.GetByIdAsync(id);

            if (resource == null)
                return null;

            return new ResourceResponseDto
            {
                Id = resource.Id,
                CategoryId = resource.CategoryId,
                Name = resource.Name,
                Description = resource.Description,
                Price = resource.Price,
                Capacity = resource.Capacity,
                Location = resource.Location,
                IsAvailable = resource.IsAvailable
            };
        }
            }

            public async Task<bool> UpdateAsync(Guid id, UpdateResourceDto dto)
        {
            var resource = await _resourceRepository.GetByIdAsync(id);

            if (resource == null)
            {
                return false;
            }

            resource.CategoryId = dto.CategoryId;
            resource.Name = dto.Name;
            resource.Description = dto.Description;
            resource.Price = dto.Price;
            resource.Capacity = dto.Capacity;
            resource.Location = dto.Location;
            resource.IsAvailable = dto.IsAvailable;
            resource.UpdatedAt = DateTime.UtcNow;

            await _resourceRepository.UpdateAsync(resource);

            return true;
        }
            

            public async Task<bool> DeleteAsync(Guid id)
         
        {
            var resource = await _resourceRepository.GetByIdAsync(id);

            if (resource == null)
            {
                return false;
            }

            await _resourceRepository.DeleteAsync(resource);

            return true;
        }

        public async Task<IEnumerable<ResourceResponseDto>> GetByCategoryAsync(Guid categoryId)
        {
            var resources = await _resourceRepository.GetByCategoryAsync(categoryId);

            return resources.Select(r => new ResourceResponseDto
            {
                Id = r.Id,
                CategoryId = r.CategoryId,
                Name = r.Name,
                Description = r.Description,
                Price = r.Price,
                Capacity = r.Capacity,
                Location = r.Location,
                IsAvailable = r.IsAvailable
            });
        }
        public async Task<IEnumerable<ResourceResponseDto>> SearchAsync(string searchTerm)
        {
            var resources = await _resourceRepository.SearchAsync(searchTerm);

            return resources.Select(r => new ResourceResponseDto
            {
                Id = r.Id,
                CategoryId = r.CategoryId,
                Name = r.Name,
                Description = r.Description,
                Price = r.Price,
                Capacity = r.Capacity,
                Location = r.Location,
                IsAvailable = r.IsAvailable
            });
        }

            public async Task<IEnumerable<ResourceResponseDto>> GetFeaturedAsync()
        {
            var resources = await _resourceRepository.GetFeaturedAsync();

            return resources.Select(r => new ResourceResponseDto
            {
                Id = r.Id,
                CategoryId = r.CategoryId,
                Name = r.Name,
                Description = r.Description,
                Price = r.Price,
                Capacity = r.Capacity,
                Location = r.Location,
                IsAvailable = r.IsAvailable
            });
        }
        public async Task<IEnumerable<ResourceResponseDto>> GetLatestAsync()
        {
            var resources = await _resourceRepository.GetLatestAsync();

            return resources.Select(resource => new ResourceResponseDto
            {
                Id = resource.Id,
                CategoryId = resource.CategoryId,
                Name = resource.Name,
                Description = resource.Description,
                Price = resource.Price,
                Capacity = resource.Capacity,
                Location = resource.Location,
                IsAvailable = resource.IsAvailable
            });
        }
    }
    }
        
    



