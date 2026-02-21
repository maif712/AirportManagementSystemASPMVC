using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace AirportManagementSystemASPMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}

