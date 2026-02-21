using System;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models
{
    public class Reservation
    {
        public Guid ReservationId { get; set; } = Guid.NewGuid();

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public Guid FlightId { get; set; }

        [Required]
        public Guid SeatId { get; set; }

        public DateTime ReservationDate { get; set; } = DateTime.UtcNow;

        [Required, StringLength(20)]
        public string Status { get; set; } = "Confirmed";

        public ApplicationUser User { get; set; } = null!;
        public Flight Flight { get; set; } = null!;
        public Seat Seat { get; set; } = null!;
    }
}

