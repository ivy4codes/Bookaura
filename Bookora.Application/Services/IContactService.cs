using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookora.Application.DTOs.Contact;

namespace Bookora.Application.Services
{
    
    
        public interface IContactService
        {
            Task<ContactResponseDto> CreateAsync(CreateContactDto dto);

            Task<IEnumerable<ContactResponseDto>> GetAllAsync();
        }
    
}
