using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models
{
    public class Flight
    {
        public Guid FlightId { get; set; } = Guid.NewGuid();

        [Required, StringLength(10)]
        public string FlightNumber { get; set; } = string.Empty;

        [Required]
        public Guid OriginAirportId { get; set; }

        [Required]
        public Guid DestinationAirportId { get; set; }

        [Required]
        public Guid AircraftId { get; set; }

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Range(0, 100000)]
        public decimal BasePrice { get; set; }

        public Airport OriginAirport { get; set; } = null!;
        public Airport DestinationAirport { get; set; } = null!;
        public Aircraft Aircraft { get; set; } = null!;

        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
