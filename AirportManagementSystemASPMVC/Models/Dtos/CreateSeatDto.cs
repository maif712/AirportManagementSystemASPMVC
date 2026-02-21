using System;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models.Dtos
{
    public class CreateSeatDto
    {
        [Required]
        public Guid FlightId { get; set; }

        [Required, StringLength(5)]
        public string SeatNumber { get; set; } = string.Empty;

        public bool IsReserved { get; set; }
    }
}
