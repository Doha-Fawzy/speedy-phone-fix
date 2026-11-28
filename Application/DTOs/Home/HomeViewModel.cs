using System.Collections.Generic;
using SPEEDYPHONEFIX.v2.Application.DTOs.Category;
using SPEEDYPHONEFIX.v2.Application.DTOs.Review;

namespace SPEEDYPHONEFIX.v2.Application.DTOs.Home
{
    /// <summary>
    /// Composite ViewModel for the public Home Page containing dynamic storefront data.
    /// </summary>
    public class HomeViewModel
    {
        public IEnumerable<CategoryListDto> Categories { get; set; } = new List<CategoryListDto>();
        public IEnumerable<ServiceListDto> Services { get; set; } = new List<ServiceListDto>();
        public IEnumerable<WeRepairListDto> WeRepairs { get; set; } = new List<WeRepairListDto>();

        // Customer Reviews & Storefront Ratings
        public IEnumerable<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
        public double AverageRating { get; set; } = 5.0;
        public int TotalReviewsCount { get; set; } = 0;
    }
}
