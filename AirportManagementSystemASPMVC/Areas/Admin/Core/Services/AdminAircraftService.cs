using AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces;
using AirportManagementSystemASPMVC.Data;
using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Services
{
    public class AdminAircraftService : IAdminAircraftService
    {
        private readonly ApplicationDbContext _context;

        public AdminAircraftService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Aircraft>> GetAllAircraftsAsync()
        {
            try
            {
                return await _context.Aircrafts.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving aircrafts.", ex);
            }
        }

        public async Task<Aircraft?> GetAircraftByIdAsync(Guid id)
        {
            try
            {
                return await _context.Aircrafts.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving aircraft with ID {id}.", ex);
            }
        }

        public async Task<bool> CreateAircraftAsync(CreateAircraftDto dto)
        {
            try
            {
                var aircraft = new Aircraft
                {
                    Model = dto.Model,
                    SeatCapacity = dto.SeatCapacity,
                    RegistrationNumber = dto.RegistrationNumber
                };

                _context.Aircrafts.Add(aircraft);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the aircraft.", ex);
            }
        }

        public async Task<bool> UpdateAircraftAsync(Guid id, UpdateAircraftDto dto)
        {
            try
            {
                var aircraft = await _context.Aircrafts.FindAsync(id);
                if (aircraft == null)
                    return false;

                aircraft.Model = dto.Model;
                aircraft.SeatCapacity = dto.SeatCapacity;
                aircraft.RegistrationNumber = dto.RegistrationNumber;

                _context.Aircrafts.Update(aircraft);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while updating aircraft with ID {id}.", ex);
            }
        }

        public async Task<bool> DeleteAircraftAsync(Guid id)
        {
            try
            {
                var aircraft = await _context.Aircrafts.FindAsync(id);
                if (aircraft == null)
                    return false;

                _context.Aircrafts.Remove(aircraft);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting aircraft with ID {id}.", ex);
            }
        }
    }
}
