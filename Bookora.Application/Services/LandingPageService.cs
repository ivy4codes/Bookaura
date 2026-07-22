using Bookora.Application.DTOs.LandingPage;
using Bookora.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookora.Application.Services
{
    public class LandingPageService : ILandingPageService
    {
        private readonly ICategoryService _categoryService;
        private readonly IResourceService _resourceService;
        private readonly IMarqueeService _marqueeService;

        public LandingPageService(
            ICategoryService categoryService,
            IResourceService resourceService,
            IMarqueeService marqueeService)
        {
            _categoryService = categoryService;
            _resourceService = resourceService;
            _marqueeService = marqueeService;
        }

        public async Task<LandingPageDto> GetLandingPageAsync()
        {
            return new LandingPageDto
            {
                Marquee = await _marqueeService.GetAllAsync(),
                Categories = await _categoryService.GetAllAsync(),
                FeaturedResources = await _resourceService.GetFeaturedAsync(),
                LatestResources = await _resourceService.GetLatestAsync()
            };
        }
    }
}




