using AirportManagementSystemASPMVC.Core.Interfaces;
using AirportManagementSystemASPMVC.Data;
using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AirportManagementSystemASPMVC.Core.Services
{
    public class HomeService : IHomeService
    {
        private readonly ApplicationDbContext _context;

        public HomeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<HomeViewModel> GetHomePageDataAsync()
        {
            try
            {
                var airports = await _context.Airports.ToListAsync();
                var flights = await _context.Flights
                    .Include(f => f.OriginAirport)
                    .Include(f => f.DestinationAirport)
                    .Include(f => f.Aircraft)
                    .OrderByDescending(f => f.FlightId)
                    .Take(6)
                    .ToListAsync();

                var totalUsers = await _context.Users.CountAsync();

                return new HomeViewModel
                {
                    Airports = airports,
                    FeaturedFlights = flights,
                    TotalFlights = await _context.Flights.CountAsync(),
                    TotalAirports = airports.Count,
                    RegisteredUsers = totalUsers
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving home page data.", ex);
            }
        }
    }
}
