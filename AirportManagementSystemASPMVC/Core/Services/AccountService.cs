using AirportManagementSystemASPMVC.Core.Interfaces;
using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace AirportManagementSystemASPMVC.Core.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
        {
            try
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "User");
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred during registration.", ex);
            }
        }

        public async Task<SignInResult> LoginAsync(LoginViewModel model)
        {
            try
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred during login.", ex);
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                await _signInManager.SignOutAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred during logout.", ex);
            }
        }

        public async Task<IdentityResult> CreateRolesAsync(string[] roles)
        {
            try
            {
                IdentityResult result = IdentityResult.Success;

                foreach (var role in roles)
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                    {
                        result = await _roleManager.CreateAsync(new IdentityRole(role));
                        if (!result.Succeeded)
                            break;
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating roles.", ex);
            }
        }

        public async Task<IdentityResult> CreateAdminAsync(string email, string password, string fullName)
        {
            try
            {
                var existingUser = await _userManager.FindByEmailAsync(email);
                if (existingUser != null)
                    return IdentityResult.Success;

                var admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName
                };

                var result = await _userManager.CreateAsync(admin, password);

                if (result.Succeeded)
                    await _userManager.AddToRoleAsync(admin, "Admin");

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating admin user.", ex);
            }
        }
    }
}
