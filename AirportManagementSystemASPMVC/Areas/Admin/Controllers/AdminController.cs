using AirportManagementSystemASPMVC.Areas.Admin.Core.Interfaces;
using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AirportManagementSystemASPMVC.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminDashboardService _dashboardService;
        private readonly IAdminAirportService _airportService;
        private readonly IAdminAircraftService _aircraftService;
        private readonly IAdminFlightService _flightService;

        public AdminController(
            IAdminDashboardService dashboardService,
            IAdminAirportService airportService,
            IAdminAircraftService aircraftService,
            IAdminFlightService flightService)
        {
            _dashboardService = dashboardService;
            _airportService = airportService;
            _aircraftService = aircraftService;
            _flightService = flightService;
        }

        // -----------------------------
        // DASHBOARD
        // -----------------------------
        public async Task<IActionResult> Index()
        {
            try
            {
                var dashboardData = await _dashboardService.GetDashboardDataAsync();
                ViewBag.Flights = dashboardData.TotalFlights;
                ViewBag.Airports = dashboardData.TotalAirports;
                ViewBag.Reservations = dashboardData.TotalReservations;
                return View(dashboardData.RecentReservations);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving dashboard data.");
                return View(new List<Reservation>());
            }
        }


        // ============================================================
        // AIRPORT CRUD
        // ============================================================

        public async Task<IActionResult> Airports()
        {
            try
            {
                var airports = await _airportService.GetAllAirportsAsync();
                return View(airports);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving airports.");
                return View(new List<Airport>());
            }
        }

        public IActionResult CreateAirport() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAirport(CreateAirportDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _airportService.CreateAirportAsync(dto);
                return RedirectToAction(nameof(Airports));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while creating the airport.");
                return View(dto);
            }
        }

        public async Task<IActionResult> EditAirport(Guid id)
        {
            try
            {
                var airport = await _airportService.GetAirportByIdAsync(id);
                if (airport == null) return NotFound();
                return View(airport);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving the airport.");
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAirport(Guid id, UpdateAirportDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                var success = await _airportService.UpdateAirportAsync(id, dto);
                if (!success) return NotFound();
                return RedirectToAction(nameof(Airports));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the airport.");
                return View(dto);
            }
        }

        public async Task<IActionResult> DeleteAirport(Guid id)
        {
            try
            {
                var airport = await _airportService.GetAirportByIdAsync(id);
                if (airport == null) return NotFound();
                return View(airport);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving the airport.");
                return NotFound();
            }
        }

        [HttpPost, ActionName("DeleteAirport")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAirportConfirmed(Guid id)
        {
            try
            {
                var success = await _airportService.DeleteAirportAsync(id);
                if (!success) return NotFound();
                return RedirectToAction(nameof(Airports));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while deleting the airport.");
                return NotFound();
            }
        }

        // ============================================================
        // AIRCRAFT CRUD
        // ============================================================

        public async Task<IActionResult> Aircrafts()
        {
            try
            {
                var aircrafts = await _aircraftService.GetAllAircraftsAsync();
                return View(aircrafts);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving aircrafts.");
                return View(new List<Aircraft>());
            }
        }

        public IActionResult CreateAircraft() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAircraft(CreateAircraftDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _aircraftService.CreateAircraftAsync(dto);
                return RedirectToAction(nameof(Aircrafts));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while creating the aircraft.");
                return View(dto);
            }
        }

        public async Task<IActionResult> EditAircraft(Guid id)
        {
            try
            {
                var aircraft = await _aircraftService.GetAircraftByIdAsync(id);
                if (aircraft == null) return NotFound();
                return View(aircraft);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving the aircraft.");
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAircraft(Guid id, UpdateAircraftDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                var success = await _aircraftService.UpdateAircraftAsync(id, dto);
                if (!success) return NotFound();
                return RedirectToAction(nameof(Aircrafts));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the aircraft.");
                return View(dto);
            }
        }

        public async Task<IActionResult> DeleteAircraft(Guid id)
        {
            try
            {
                var aircraft = await _aircraftService.GetAircraftByIdAsync(id);
                if (aircraft == null) return NotFound();
                return View(aircraft);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving the aircraft.");
                return NotFound();
            }
        }

        [HttpPost, ActionName("DeleteAircraft")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAircraftConfirmed(Guid id)
        {
            try
            {
                var success = await _aircraftService.DeleteAircraftAsync(id);
                if (!success) return NotFound();
                return RedirectToAction(nameof(Aircrafts));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while deleting the aircraft.");
                return NotFound();
            }
        }

        // ============================================================
        // FLIGHT CRUD
        // ============================================================

        public async Task<IActionResult> Flights()
        {
            try
            {
                var flights = await _flightService.GetAllFlightsAsync();
                return View(flights);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving flights.");
                return View(new List<Flight>());
            }
        }

        public async Task<IActionResult> CreateFlight()
        {
            try
            {
                var dropdownData = await _flightService.GetFlightDropdownDataAsync();
                ViewBag.Airports = dropdownData.Airports;
                ViewBag.Aircrafts = dropdownData.Aircrafts;
                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving dropdown data.");
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFlight(CreateFlightDto dto)
        {
            if (!ModelState.IsValid)
            {
                var dropdownData = await _flightService.GetFlightDropdownDataAsync();
                ViewBag.Airports = dropdownData.Airports;
                ViewBag.Aircrafts = dropdownData.Aircrafts;
                return View(dto);
            }

            try
            {
                await _flightService.CreateFlightAsync(dto);
                return RedirectToAction(nameof(Flights));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while creating the flight.");
                var dropdownData = await _flightService.GetFlightDropdownDataAsync();
                ViewBag.Airports = dropdownData.Airports;
                ViewBag.Aircrafts = dropdownData.Aircrafts;
                return View(dto);
            }
        }

        public async Task<IActionResult> EditFlight(Guid id)
        {
            try
            {
                var flight = await _flightService.GetFlightByIdAsync(id);
                if (flight == null) return NotFound();

                var dropdownData = await _flightService.GetFlightDropdownDataAsync();
                ViewBag.Airports = dropdownData.Airports;
                ViewBag.Aircrafts = dropdownData.Aircrafts;
                return View(flight);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving the flight.");
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFlight(Guid id, UpdateFlightDto dto)
        {
            if (!ModelState.IsValid)
            {
                var dropdownData = await _flightService.GetFlightDropdownDataAsync();
                ViewBag.Airports = dropdownData.Airports;
                ViewBag.Aircrafts = dropdownData.Aircrafts;
                return View(dto);
            }

            try
            {
                var success = await _flightService.UpdateFlightAsync(id, dto);
                if (!success) return NotFound();
                return RedirectToAction(nameof(Flights));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the flight.");
                var dropdownData = await _flightService.GetFlightDropdownDataAsync();
                ViewBag.Airports = dropdownData.Airports;
                ViewBag.Aircrafts = dropdownData.Aircrafts;
                return View(dto);
            }
        }

        public async Task<IActionResult> DeleteFlight(Guid id)
        {
            try
            {
                var flight = await _flightService.GetFlightByIdAsync(id);
                if (flight == null) return NotFound();
                return View(flight);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving the flight.");
                return NotFound();
            }
        }

        [HttpPost, ActionName("DeleteFlight")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFlightConfirmed(Guid id)
        {
            try
            {
                var success = await _flightService.DeleteFlightAsync(id);
                if (!success) return NotFound();
                return RedirectToAction(nameof(Flights));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while deleting the flight.");
                return NotFound();
            }
        }
    }
}

