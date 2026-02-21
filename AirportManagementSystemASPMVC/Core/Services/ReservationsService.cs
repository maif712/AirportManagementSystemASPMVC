using AirportManagementSystemASPMVC.Core.Interfaces;
using AirportManagementSystemASPMVC.Data;
using AirportManagementSystemASPMVC.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AirportManagementSystemASPMVC.Core.Services
{
    public class ReservationsService : IReservationsService
    {
        private readonly ApplicationDbContext _context;

        public ReservationsService(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? GetUserIdFromClaims(ClaimsPrincipal user)
        {
            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public async Task<Flight?> GetFlightWithSeatsAsync(Guid flightId)
        {
            try
            {
                var flight = await _context.Flights
                    .Include(f => f.Seats)
                    .Include(f => f.OriginAirport)
                    .Include(f => f.DestinationAirport)
                    .Include(f => f.Aircraft)
                    .FirstOrDefaultAsync(f => f.FlightId == flightId);

                if (flight != null && !flight.Seats.Any())
                {
                    var aircraft = await _context.Aircrafts.FindAsync(flight.AircraftId);
                    if (aircraft != null)
                    {
                        for (int i = 1; i <= aircraft.SeatCapacity; i++)
                        {
                            var seat = new Seat
                            {
                                FlightId = flight.FlightId,
                                SeatNumber = i.ToString()
                            };
                            _context.Seats.Add(seat);
                        }
                        await _context.SaveChangesAsync();

                        flight = await _context.Flights
                            .Include(f => f.Seats)
                            .Include(f => f.OriginAirport)
                            .Include(f => f.DestinationAirport)
                            .FirstAsync(f => f.FlightId == flightId);
                    }
                }

                return flight;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving flight with seats for ID {flightId}.", ex);
            }
        }

        public async Task<bool> BookSeatAsync(Guid flightId, Guid seatId, ClaimsPrincipal user)
        {
            try
            {
                var userId = GetUserIdFromClaims(user);
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("User ID could not be retrieved from claims.");

                var seat = await _context.Seats
                    .Include(s => s.Flight)
                    .FirstOrDefaultAsync(s => s.SeatId == seatId && s.FlightId == flightId);

                if (seat == null)
                    return false;

                if (seat.IsReserved)
                    throw new Exception("Seat already reserved. Please choose another seat.");

                var existing = await _context.Reservations
                    .AnyAsync(r => r.FlightId == flightId && r.UserId == userId && r.Status == "Confirmed");

                if (existing)
                    throw new Exception("You already have a reservation for this flight.");

                seat.IsReserved = true;

                var reservation = new Reservation
                {
                    FlightId = flightId,
                    SeatId = seatId,
                    UserId = userId,
                    ReservationDate = DateTime.UtcNow,
                    Status = "Confirmed"
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while booking the seat.", ex);
            }
        }

        public async Task<List<Reservation>> GetUserReservationsAsync(ClaimsPrincipal user)
        {
            try
            {
                var userId = GetUserIdFromClaims(user);
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("User ID could not be retrieved from claims.");

                var reservations = await _context.Reservations
                    .Include(r => r.Flight)
                        .ThenInclude(f => f.OriginAirport)
                    .Include(r => r.Flight)
                        .ThenInclude(f => f.DestinationAirport)
                    .Include(r => r.Seat)
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.ReservationDate)
                    .ToListAsync();

                return reservations;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving reservations.", ex);
            }
        }

        public async Task<bool> CancelReservationAsync(Guid reservationId, ClaimsPrincipal user)
        {
            try
            {
                var userId = GetUserIdFromClaims(user);
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("User ID could not be retrieved from claims.");

                var reservation = await _context.Reservations
                    .Include(r => r.Seat)
                    .FirstOrDefaultAsync(r => r.ReservationId == reservationId && r.UserId == userId);

                if (reservation == null)
                    return false;

                reservation.Status = "Cancelled";
                reservation.Seat.IsReserved = false;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while cancelling the reservation.", ex);
            }
        }
    }
}
