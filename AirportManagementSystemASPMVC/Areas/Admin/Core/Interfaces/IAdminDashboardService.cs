using AirportManagementSystemASPMVC.Models;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces
{
    public interface IAdminDashboardService
    {
        Task<AdminDashboardData> GetDashboardDataAsync();
    }

    public class AdminDashboardData
    {
        public int TotalFlights { get; set; }
        public int TotalAirports { get; set; }
        public int TotalReservations { get; set; }
        public List<Reservation> RecentReservations { get; set; } = new();
    }
}
