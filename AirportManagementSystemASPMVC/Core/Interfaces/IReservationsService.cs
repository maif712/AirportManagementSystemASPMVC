using AirportManagementSystemASPMVC.Models;
using System.Security.Claims;

namespace AirportManagementSystemASPMVC.Core.Interfaces
{
    public interface IReservationsService
    {
        Task<Flight?> GetFlightWithSeatsAsync(Guid flightId);
        Task<bool> BookSeatAsync(Guid flightId, Guid seatId, ClaimsPrincipal user);
        Task<List<Reservation>> GetUserReservationsAsync(ClaimsPrincipal user);
        Task<bool> CancelReservationAsync(Guid reservationId, ClaimsPrincipal user);
    }
}
