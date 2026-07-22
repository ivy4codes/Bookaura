using Bookora.Application.Services;
using Microsoft.AspNetCore.Mvc;


namespace Bookora.API.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
        public class LandingPageController : ControllerBase
        {
            private readonly ILandingPageService _landingPageService;

            public LandingPageController(ILandingPageService landingPageService)
            {
                _landingPageService = landingPageService;
            }

            [HttpGet]
            public async Task<IActionResult> Get()
            {
                var result = await _landingPageService.GetLandingPageAsync();
                return Ok(result);
            }
        }
}

