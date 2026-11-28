using System.Collections.Generic;
using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Review;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    /// <summary>
    /// Service contract for managing storefront customer reviews and testimonials.
    /// </summary>
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetApprovedReviewsAsync();
        Task<(double AverageRating, int TotalCount)> GetReviewSummaryAsync();
        Task<bool> SubmitReviewAsync(CreateReviewDto dto);
    }
}

