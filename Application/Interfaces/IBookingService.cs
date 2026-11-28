using System.Threading.Tasks;
using SPEEDYPHONEFIX.v2.Application.DTOs.Booking;

namespace SPEEDYPHONEFIX.v2.Application.Interfaces
{
    public interface IBookingService
    {
        Task<bool> CreateBookingAsync(BookingViewModel model);
    }
}
