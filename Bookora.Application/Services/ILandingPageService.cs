using Bookora.Application.DTOs.LandingPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Bookora.Application.Services
{
        public interface ILandingPageService
        {
            Task<LandingPageDto> GetLandingPageAsync();
        }
}

