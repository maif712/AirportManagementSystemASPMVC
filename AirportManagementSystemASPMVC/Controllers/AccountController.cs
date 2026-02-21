using AirportManagementSystemASPMVC.Core.Interfaces;
using AirportManagementSystemASPMVC.Models;
using AirportManagementSystemASPMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AirportMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // ---------------------------------------------------------
        // REGISTER
        // ---------------------------------------------------------
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _accountService.RegisterAsync(model);

                if (result.Succeeded)
                {
                    await _accountService.LoginAsync(new LoginViewModel 
                    { 
                        Email = model.Email, 
                        Password = model.Password, 
                        RememberMe = false 
                    });
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred during registration. Please try again.");
                return View(model);
            }
        }

        // ---------------------------------------------------------
        // LOGIN
        // ---------------------------------------------------------
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _accountService.LoginAsync(model);

                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl))
                        return Redirect(returnUrl);

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Invalid login attempt.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred during login. Please try again.");
                return View(model);
            }
        }

        // ---------------------------------------------------------
        // LOGOUT
        // ---------------------------------------------------------
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _accountService.LogoutAsync();
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred during logout. Please try again.");
                return RedirectToAction("Index", "Home");
            }
        }

        // ---------------------------------------------------------
        // CREATE ROLES (Admin/User)
        // ---------------------------------------------------------
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateRoles()
        {
            try
            {
                string[] roles = { "Admin", "User" };
                var result = await _accountService.CreateRolesAsync(roles);

                if (result.Succeeded)
                    return Content("Roles created successfully.");

                return Content("An error occurred while creating roles.");
            }
            catch (Exception ex)
            {
                return Content("An error occurred while creating roles.");
            }
        }

        // ---------------------------------------------------------
        // CREATE DEFAULT ADMIN USER
        // ---------------------------------------------------------
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAdmin()
        {
            try
            {
                var result = await _accountService.CreateAdminAsync("admin@airport.com", "Admin123!", "System Administrator");

                if (result.Succeeded)
                    return Content("Admin user created successfully.");

                return Content("Admin user already exists or an error occurred.");
            }
            catch (Exception ex)
            {
                return Content("An error occurred while creating admin user.");
            }
        }
    }
}
