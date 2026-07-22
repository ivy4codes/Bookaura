using Bookora.Application.DTOs.Resource;
using Bookora.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookora.API.Controllers
{
 
        [ApiController]
        [Route("api/[controller]")]
        public class ResourceController : ControllerBase
        {
            private readonly IResourceService _resourceService;

            public ResourceController(IResourceService resourceService)
            {
                _resourceService = resourceService;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var resources = await _resourceService.GetAllAsync();
                return Ok(resources);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(Guid id)
            {
                var resource = await _resourceService.GetByIdAsync(id);

                if (resource == null)
                    return NotFound();

                return Ok(resource);
            }

            [HttpPost]
            public async Task<IActionResult> Create(CreateResourceDto dto)
            {
                var createdResource = await _resourceService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdResource.Id },
                    createdResource);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(Guid id, UpdateResourceDto dto)
            {
                var updated = await _resourceService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound();

                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(Guid id)
            {
                var deleted = await _resourceService.DeleteAsync(id);

                if (!deleted)
                    return NotFound();

                return NoContent();
            }
           [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string searchTerm)
        {
            var resources = await _resourceService.SearchAsync(searchTerm);
            return Ok(resources);

        }
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(Guid categoryId)
        {
            var resources = await _resourceService.GetByCategoryAsync(categoryId);
            return Ok(resources);
        }

        [HttpGet("featured")]
        public async Task<IActionResult> GetFeatured()
        {
            var resources = await _resourceService.GetFeaturedAsync();
            return Ok(resources);
        }

        [HttpGet("latest")]
        public async Task<IActionResult> GetLatest()
        {
            var resources = await _resourceService.GetLatestAsync();
            return Ok(resources);
        }
    }
    }


