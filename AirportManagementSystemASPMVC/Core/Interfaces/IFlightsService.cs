using AirportManagementSystemASPMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace AirportManagementSystemASPMVC.Core.Interfaces
{
    public interface IFlightsService
    {
        Task<List<Flight>> SearchFlightsAsync(string? origin, string? destination, DateTime? date);
        Task<Flight?> GetFlightDetailsAsync(Guid id);
    }
}
