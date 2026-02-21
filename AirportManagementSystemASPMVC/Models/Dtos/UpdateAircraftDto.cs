using System;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models.Dtos
{
    public class UpdateAircraftDto
    {
        [Required]
        public Guid AircraftId { get; set; }

        [Required, StringLength(100)]
        public string Model { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int SeatCapacity { get; set; }

        [Required, StringLength(50)]
        public string RegistrationNumber { get; set; } = string.Empty;
    }
}
