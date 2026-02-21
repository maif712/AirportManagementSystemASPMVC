using AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces;
using AirportManagementSystemASPMVC.Data;
using AirportManagementSystemASPMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AdminDashboardData> GetDashboardDataAsync()
        {
            try
            {
                var totalFlights = await _context.Flights.CountAsync();
                var totalAirports = await _context.Airports.CountAsync();
                var totalReservations = await _context.Reservations.CountAsync();

                var recentReservations = await _context.Reservations
                    .Include(r => r.Flight)
                    .ThenInclude(f => f.OriginAirport)
                    .Include(r => r.Flight)
                    .ThenInclude(f => f.DestinationAirport)
                    .Include(r => r.Seat)
                    .OrderByDescending(r => r.ReservationDate)
                    .Take(5)
                    .ToListAsync();

                return new AdminDashboardData
                {
                    TotalFlights = totalFlights,
                    TotalAirports = totalAirports,
                    TotalReservations = totalReservations,
                    RecentReservations = recentReservations
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving dashboard data.", ex);
            }
        }
    }
}
