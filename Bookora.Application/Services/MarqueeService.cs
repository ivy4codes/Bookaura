using Bookora.Application.DTOs.Marquee;
using Bookora.Application.Repositories;
using Bookora.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.Services
{
        public class MarqueeService : IMarqueeService
        {
            private readonly IMarqueeRepository _marqueeRepository;

            public MarqueeService(IMarqueeRepository marqueeRepository)
            {
                _marqueeRepository = marqueeRepository;
            }

            public async Task<MarqueeResponseDto> CreateAsync(CreateMarqueeDto dto)
            {
                var marquee = new Marquee
                {
                    Id = Guid.NewGuid(),
                    Title = dto.Title,
                    ImageUrl = dto.ImageUrl,
                    DisplayOrder = dto.DisplayOrder,
                    IsActive = dto.IsActive,
                    CreatedAt = DateTime.UtcNow
                };

                var created = await _marqueeRepository.AddAsync(marquee);

                return new MarqueeResponseDto
                {
                    Id = created.Id,
                    Title = created.Title,
                    ImageUrl = created.ImageUrl,
                    DisplayOrder = created.DisplayOrder,
                    IsActive = created.IsActive
                };
            }

            public async Task<IEnumerable<MarqueeResponseDto>> GetAllAsync()
            {
                var marquees = await _marqueeRepository.GetAllAsync();

                return marquees.Select(m => new MarqueeResponseDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    ImageUrl = m.ImageUrl,
                    DisplayOrder = m.DisplayOrder,
                    IsActive = m.IsActive
                });
            }
        }
    
}

