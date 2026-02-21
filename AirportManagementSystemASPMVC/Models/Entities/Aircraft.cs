using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models
{
    public class Aircraft
    {
        public Guid AircraftId { get; set; } = Guid.NewGuid();

        [Required, StringLength(100)]
        public string Model { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int SeatCapacity { get; set; }

        [Required, StringLength(50)]
        public string RegistrationNumber { get; set; } = string.Empty;

        public ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}

