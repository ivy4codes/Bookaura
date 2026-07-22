using Bookora.Application.DTOs.Marquee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.Services
{
        public interface IMarqueeService
        {
            Task<MarqueeResponseDto> CreateAsync(CreateMarqueeDto dto);

            Task<IEnumerable<MarqueeResponseDto>> GetAllAsync();
        }
    
}

