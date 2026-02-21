using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.Dtos;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces
{
    public interface IAdminFlightService
    {
        Task<List<Flight>> GetAllFlightsAsync();
        Task<Flight?> GetFlightByIdAsync(Guid id);
        Task<bool> CreateFlightAsync(CreateFlightDto dto);
        Task<bool> UpdateFlightAsync(Guid id, UpdateFlightDto dto);
        Task<bool> DeleteFlightAsync(Guid id);
        Task<AdminFlightDropdownData> GetFlightDropdownDataAsync();
    }

    public class AdminFlightDropdownData
    {
        public List<Airport> Airports { get; set; } = new();
        public List<Aircraft> Aircrafts { get; set; } = new();
    }
}
