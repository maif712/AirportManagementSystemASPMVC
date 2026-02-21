using System;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models.Dtos
{
    public class UpdateReservationDto
    {
        [Required]
        public Guid ReservationId { get; set; }

        [Required]
        public Guid FlightId { get; set; }

        [Required]
        public Guid SeatId { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Confirmed";
    }
}
