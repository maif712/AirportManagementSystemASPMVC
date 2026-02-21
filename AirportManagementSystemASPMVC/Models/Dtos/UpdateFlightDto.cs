using System;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models.Dtos
{
    public class UpdateFlightDto
    {
        [Required]
        public Guid FlightId { get; set; }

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
    }
}
