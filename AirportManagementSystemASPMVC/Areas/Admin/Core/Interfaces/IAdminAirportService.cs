using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.Dtos;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces
{
    public interface IAdminAirportService
    {
        Task<List<Airport>> GetAllAirportsAsync();
        Task<Airport?> GetAirportByIdAsync(Guid id);
        Task<bool> CreateAirportAsync(CreateAirportDto dto);
        Task<bool> UpdateAirportAsync(Guid id, UpdateAirportDto dto);
        Task<bool> DeleteAirportAsync(Guid id);
    }
}
