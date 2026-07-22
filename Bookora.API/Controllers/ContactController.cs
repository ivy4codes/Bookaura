using Bookora.Application.DTOs.Contact;
using Bookora.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookora.API.Controllers
{
    public class ContactController;
    
namespace Bookora.API.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class ContactController : ControllerBase
        {
            private readonly IContactService _contactService;

            public ContactController(IContactService contactService)
            {
                _contactService = contactService;
            }

            [HttpPost]
            public async Task<IActionResult> Create(CreateContactDto dto)
            {
                var result = await _contactService.CreateAsync(dto);
                return Ok(result);
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var result = await _contactService.GetAllAsync();
                return Ok(result);
            }
        }
    }
}

