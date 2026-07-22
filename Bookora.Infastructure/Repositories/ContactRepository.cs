using Bookora.Application.Repositories;
using Bookora.Domain.Entities;
using Bookora.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Bookora.Infrastructure.Repositories
{

        public class ContactRepository : IContactRepository
        {
            private readonly BookoraDbContext _context;

            public ContactRepository(BookoraDbContext context)
            {
                _context = context;
            }

            public async Task<ContactMessage> AddAsync(ContactMessage contactMessage)
            {
                await _context.ContactMessages.AddAsync(contactMessage);
                await _context.SaveChangesAsync();

                return contactMessage;
            }

            public async Task<IEnumerable<ContactMessage>> GetAllAsync()
            {
                return await _context.ContactMessages.ToListAsync();
            }
        }
    }


