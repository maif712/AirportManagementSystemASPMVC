using AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces;
using AirportManagementSystemASPMVC.Data;
using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AirportManagementSystemASPMVC.Areas.Admin.Core.Services
{
    public class AdminFlightService : IAdminFlightService
    {
        private readonly ApplicationDbContext _context;

        public AdminFlightService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Flight>> GetAllFlightsAsync()
        {
            try
            {
                return await _context.Flights
                    .Include(f => f.OriginAirport)
                    .Include(f => f.DestinationAirport)
                    .Include(f => f.Aircraft)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving flights.", ex);
            }
        }

        public async Task<Flight?> GetFlightByIdAsync(Guid id)
        {
            try
            {
                return await _context.Flights
                    .Include(f => f.OriginAirport)
                    .Include(f => f.DestinationAirport)
                    .Include(f => f.Aircraft)
                    .FirstOrDefaultAsync(f => f.FlightId == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving flight with ID {id}.", ex);
            }
        }

        public async Task<bool> CreateFlightAsync(CreateFlightDto dto)
        {
            try
            {
                var flight = new Flight
                {
                    FlightNumber = dto.FlightNumber,
                    OriginAirportId = dto.OriginAirportId,
                    DestinationAirportId = dto.DestinationAirportId,
                    AircraftId = dto.AircraftId,
                    DepartureTime = dto.DepartureTime,
                    ArrivalTime = dto.ArrivalTime,
                    BasePrice = dto.BasePrice
                };

                _context.Flights.Add(flight);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the flight.", ex);
            }
        }

        public async Task<bool> UpdateFlightAsync(Guid id, UpdateFlightDto dto)
        {
            try
            {
                var flight = await _context.Flights.FindAsync(id);
                if (flight == null)
                    return false;

                flight.FlightNumber = dto.FlightNumber;
                flight.OriginAirportId = dto.OriginAirportId;
                flight.DestinationAirportId = dto.DestinationAirportId;
                flight.AircraftId = dto.AircraftId;
                flight.DepartureTime = dto.DepartureTime;
                flight.ArrivalTime = dto.ArrivalTime;
                flight.BasePrice = dto.BasePrice;

                _context.Flights.Update(flight);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while updating flight with ID {id}.", ex);
            }
        }

        public async Task<bool> DeleteFlightAsync(Guid id)
        {
            try
            {
                var flight = await _context.Flights.FindAsync(id);
                if (flight == null)
                    return false;

                _context.Flights.Remove(flight);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting flight with ID {id}.", ex);
            }
        }

        public async Task<AdminFlightDropdownData> GetFlightDropdownDataAsync()
        {
            try
            {
                var airports = await _context.Airports.ToListAsync();
                var aircrafts = await _context.Aircrafts.ToListAsync();

                return new AdminFlightDropdownData
                {
                    Airports = airports,
                    Aircrafts = aircrafts
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving dropdown data.", ex);
            }
        }
    }
}
