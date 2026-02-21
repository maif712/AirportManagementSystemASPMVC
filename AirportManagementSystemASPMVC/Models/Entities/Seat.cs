using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models
{
    public class Seat
    {
        public Guid SeatId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid FlightId { get; set; }

        [Required, StringLength(5)]
        public string SeatNumber { get; set; } = string.Empty;

        public bool IsReserved { get; set; }

        public Flight Flight { get; set; } = null!;
        public Reservation? Reservation { get; set; }
    }
}
