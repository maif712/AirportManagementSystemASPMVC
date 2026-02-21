using AirportManagementSystemASPMVC.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AirportMvc.Controllers
{
    public class FlightsController : Controller
    {
        private readonly IFlightsService _flightsService;

        public FlightsController(IFlightsService flightsService)
        {
            _flightsService = flightsService;
        }

        // GET: Flights/Search
        public async Task<IActionResult> Search(string? origin, string? destination, DateTime? date)
        {
            try
            {
                var flights = await _flightsService.SearchFlightsAsync(origin, destination, date);
                return View(flights);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while searching for flights. Please try again.");
                return View(new List<AirportManagementSystemASPMVC.Models.Flight>());
            }
        }

        // GET: Flights/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                var flight = await _flightsService.GetFlightDetailsAsync(id);

                if (flight == null)
                    return NotFound();

                return View(flight);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving flight details. Please try again.");
                return NotFound();
            }
        }
    }
}

