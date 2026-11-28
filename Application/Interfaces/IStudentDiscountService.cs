using SPEEDYPHONEFIX.v2.Application.DTOs.StudentDiscount;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for retrieving student discount data.
    /// </summary>
    public interface IStudentDiscountService
    {
        /// <summary>
        /// Retrieves all active student discount entries, ordered by display order then by ID.
        /// Results are cached for performance.
        /// </summary>
        /// <returns>An enumerable collection of active <see cref="StudentDiscountDto"/> records.</returns>
        Task<IEnumerable<StudentDiscountDto>> GetActiveStudentDiscountsAsync();
    }
}
