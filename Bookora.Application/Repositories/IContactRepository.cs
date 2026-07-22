using Bookora.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.Repositories
{
        public interface IContactRepository
        {
            Task<ContactMessage> AddAsync(ContactMessage contactMessage);
            
            Task<IEnumerable<ContactMessage>> GetAllAsync();
        }
    
}


