using AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces;
using AirportManagementSystemASPMVC.Data;
using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Services
{
    public class AdminAirportService : IAdminAirportService
    {
        private readonly ApplicationDbContext _context;

        public AdminAirportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Airport>> GetAllAirportsAsync()
        {
            try
            {
                return await _context.Airports.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving airports.", ex);
            }
        }

        public async Task<Airport?> GetAirportByIdAsync(Guid id)
        {
            try
            {
                return await _context.Airports.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving airport with ID {id}.", ex);
            }
        }

        public async Task<bool> CreateAirportAsync(CreateAirportDto dto)
        {
            try
            {
                var airport = new Airport
                {
                    Code = dto.Code,
                    Name = dto.Name,
                    City = dto.City,
                    Country = dto.Country
                };

                _context.Airports.Add(airport);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the airport.", ex);
            }
        }

        public async Task<bool> UpdateAirportAsync(Guid id, UpdateAirportDto dto)
        {
            try
            {
                var airport = await _context.Airports.FindAsync(id);
                if (airport == null)
                    return false;

                airport.Code = dto.Code;
                airport.Name = dto.Name;
                airport.City = dto.City;
                airport.Country = dto.Country;

                _context.Airports.Update(airport);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while updating airport with ID {id}.", ex);
            }
        }

        public async Task<bool> DeleteAirportAsync(Guid id)
        {
            try
            {
                var airport = await _context.Airports.FindAsync(id);
                if (airport == null)
                    return false;

                _context.Airports.Remove(airport);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting airport with ID {id}.", ex);
            }
        }
    }
}
