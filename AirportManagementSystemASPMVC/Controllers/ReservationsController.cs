using AirportManagementSystemASPMVC.Core.Interfaces;
using AirportManagementSystemASPMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AirportMvc.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly IReservationsService _reservationsService;

        public ReservationsController(IReservationsService reservationsService)
        {
            _reservationsService = reservationsService;
        }

        // GET: Reservations/SelectSeat/5
        public async Task<IActionResult> SelectSeat(Guid flightId)
        {
            try
            {
                var flight = await _reservationsService.GetFlightWithSeatsAsync(flightId);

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

        // POST: Reservations/Book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(Guid flightId, Guid seatId)
        {
            try
            {
                var success = await _reservationsService.BookSeatAsync(flightId, seatId, User);

                if (success)
                    return RedirectToAction(nameof(MyReservations));

                return RedirectToAction("SelectSeat", new { flightId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction("SelectSeat", new { flightId });
            }
        }

        // GET: Reservations/MyReservations
        public async Task<IActionResult> MyReservations()
        {
            try
            {
                var reservations = await _reservationsService.GetUserReservationsAsync(User);

                return View(reservations);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while retrieving your reservations. Please try again.");
                return View(new List<Reservation>());
            }
        }

        // POST: Reservations/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid id)
        {
            try
            {
                var success = await _reservationsService.CancelReservationAsync(id, User);

                if (success)
                    return RedirectToAction(nameof(MyReservations));

                return NotFound();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while cancelling the reservation. Please try again.");
                return RedirectToAction(nameof(MyReservations));
            }
        }
    }
}

