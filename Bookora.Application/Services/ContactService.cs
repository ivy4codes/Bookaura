using Bookora.Application.DTOs.Contact;
using Bookora.Application.Repositories;
using Bookora.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.Services
{
  
        public class ContactService : IContactService
        {
            private readonly IContactRepository _contactRepository;

            public ContactService(IContactRepository contactRepository)
            {
                _contactRepository = contactRepository;
            }

            public async Task<ContactResponseDto> CreateAsync(CreateContactDto dto)
            {
                var contact = new ContactMessage
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Email = dto.Email,
                    Subject = dto.Subject,
                    Message = dto.Message,
                    SubmittedAt = DateTime.UtcNow
                };

                var created = await _contactRepository.AddAsync(contact);

                return new ContactResponseDto
                {
                    Id = created.Id,
                    Name = created.Name,
                    Email = created.Email,
                    Subject = created.Subject,
                    Message = created.Message,
                    SubmittedAt = created.SubmittedAt
                };
            }

            public async Task<IEnumerable<ContactResponseDto>> GetAllAsync()
            {
                var contacts = await _contactRepository.GetAllAsync();

                return contacts.Select(c => new ContactResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Subject = c.Subject,
                    Message = c.Message,
                    SubmittedAt = c.SubmittedAt
                });
            }
        }
    }


