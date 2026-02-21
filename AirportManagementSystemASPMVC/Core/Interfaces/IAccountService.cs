using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace AirportManagementSystemASPMVC.Core.Interfaces
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(RegisterViewModel model);
        Task<SignInResult> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
        Task<IdentityResult> CreateRolesAsync(string[] roles);
        Task<IdentityResult> CreateAdminAsync(string email, string password, string fullName);
    }
}
