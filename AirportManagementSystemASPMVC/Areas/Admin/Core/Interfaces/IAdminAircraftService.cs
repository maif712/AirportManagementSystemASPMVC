using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.Dtos;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces
{
    public interface IAdminAircraftService
    {
        Task<List<Aircraft>> GetAllAircraftsAsync();
        Task<Aircraft?> GetAircraftByIdAsync(Guid id);
        Task<bool> CreateAircraftAsync(CreateAircraftDto dto);
        Task<bool> UpdateAircraftAsync(Guid id, UpdateAircraftDto dto);
        Task<bool> DeleteAircraftAsync(Guid id);
    }
}
