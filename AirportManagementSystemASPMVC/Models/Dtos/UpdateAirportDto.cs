using System;
using System.ComponentModel.DataAnnotations;

namespace AirportManagementSystemASPMVC.Models.Dtos
{
    public class UpdateAirportDto
    {
        [Required]
        public Guid AirportId { get; set; }

        [Required, StringLength(3)]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Country { get; set; } = string.Empty;
    }
}
