using Bookora.Application.DTOs.Category;
using Bookora.Application.DTOs.Marquee;
using Bookora.Application.DTOs.Resource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Bookora.Application.DTOs.LandingPage
{
    public class LandingPageDto
    {
        public IEnumerable<CategoryResponseDto> Categories { get; set; } = new List<CategoryResponseDto>();

        public IEnumerable<ResourceResponseDto> FeaturedResources { get; set; } = new List<ResourceResponseDto>();

        public IEnumerable<ResourceResponseDto> LatestResources { get; set; } = new List<ResourceResponseDto>();

        public IEnumerable<MarqueeResponseDto> Marquee { get; set; } = new List<MarqueeResponseDto>();



    }
}



