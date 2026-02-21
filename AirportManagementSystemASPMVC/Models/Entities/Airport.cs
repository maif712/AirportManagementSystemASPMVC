using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models
{
    public class Airport
    {
        public Guid AirportId { get; set; } = Guid.NewGuid();

        [Required, StringLength(3)]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Country { get; set; } = string.Empty;

        public ICollection<Flight> OriginFlights { get; set; } = new List<Flight>();
        public ICollection<Flight> DestinationFlights { get; set; } = new List<Flight>();
    }
}
