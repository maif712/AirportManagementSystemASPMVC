using System;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models.Dtos
{
    public class CreateReservationDto
    {
        [Required]
        public Guid FlightId { get; set; }

        [Required]
        public Guid SeatId { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Confirmed";
    }
}
