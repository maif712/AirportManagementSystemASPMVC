using AirportManagementSystemASPMVC.Core.Interfaces;
using AirportManagementSystemASPMVC.Data;
using AirportManagementSystemASPMVC.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirportManagementSystemASPMVC.Core.Services
{
    public class FlightsService : IFlightsService
    {
        private readonly ApplicationDbContext _context;

        public FlightsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Flight>> SearchFlightsAsync(string? origin, string? destination, DateTime? date)
        {
            try
            {
                var flights = _context.Flights
                    .Include(f => f.OriginAirport)
                    .Include(f => f.DestinationAirport)
                    .Include(f => f.Aircraft)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(origin))
                    flights = flights.Where(f => f.OriginAirport.Code == origin);

                if (!string.IsNullOrWhiteSpace(destination))
                    flights = flights.Where(f => f.DestinationAirport.Code == destination);

                if (date.HasValue)
                {
                    var d = date.Value.Date;
                    flights = flights.Where(f => f.DepartureTime.Date == d);
                }

                return await flights.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while searching flights.", ex);
            }
        }

        public async Task<Flight?> GetFlightDetailsAsync(Guid id)
        {
            try
            {
                var flight = await _context.Flights
                    .Include(f => f.OriginAirport)
                    .Include(f => f.DestinationAirport)
                    .Include(f => f.Aircraft)
                    .Include(f => f.Seats)
                    .FirstOrDefaultAsync(f => f.FlightId == id);

                return flight;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving flight details for ID {id}.", ex);
            }
        }
    }
}
