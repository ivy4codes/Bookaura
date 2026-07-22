using Bookora.Application.DTOs.Marquee;
using Bookora.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookora.API.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class MarqueeController : ControllerBase
        {
            private readonly IMarqueeService _marqueeService;

            public MarqueeController(IMarqueeService marqueeService)
            {
                _marqueeService = marqueeService;
            }

            [HttpPost]
            public async Task<IActionResult> Create(CreateMarqueeDto dto)
            {
                var created = await _marqueeService.CreateAsync(dto);

                return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var marquees = await _marqueeService.GetAllAsync();

                return Ok(marquees);
            }
        }
}


