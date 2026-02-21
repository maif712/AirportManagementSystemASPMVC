using AirportManagementSystemASPMVC.Models;
using System.Collections.Generic;

namespace AirportManagementSystemASPMVC.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Airport> Airports { get; set; } = new();
        public List<Flight> FeaturedFlights { get; set; } = new();
        public int TotalFlights { get; set; }
        public int TotalAirports { get; set; }
        public int RegisteredUsers { get; set; }
    }
}
