using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookora.Domain.Entities;

namespace Bookora.Application.Repositories
{

    public interface INewsletterRepository 
    {
        Task<NewsletterSubscription> AddAsync(NewsletterSubscription subscription);

        Task<bool> ExistsAsync(string email);
    }

}







