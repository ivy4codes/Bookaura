using Bookora.Application.DTOs.Newsletter;
using Bookora.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookora.API.Controllers
{
      namespace Bookora.API.Controllers
     {     
        [ApiController]
        [Route("api/[controller]")]
        public class NewsletterController : ControllerBase
        {
            private readonly INewsletterService _newsletterService;

            public NewsletterController(INewsletterService newsletterService)
            {
                _newsletterService = newsletterService;
            }
 
            [HttpPost("subscribe")]
            public async Task<IActionResult> Subscribe(SubscribeNewsletterDto dto)
            {
                var result = await _newsletterService.SubscribeAsync(dto);

                return Ok(result);
            }
        }
    }
}

