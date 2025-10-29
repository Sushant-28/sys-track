using System;
using System.Threading.Tasks;
using EmployeeActivityTracker.Core.Interfaces;
using EmployeeActivityTracker.Core.Models;
using Microsoft.AspNetCore.Identity;

namespace EmployeeActivityTracker.Api.Services
{
    public class AuthService
    {
        private readonly UserManager<Employee> _userManager;
        private readonly SignInManager<Employee> _signInManager;

        public AuthService(UserManager<Employee> userManager, SignInManager<Employee> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterAsync(Employee employee, string password)
        {
            return await _userManager.CreateAsync(employee, password);
        }

        public async Task<SignInResult> LoginAsync(string username, string password)
        {
            return await _signInManager.PasswordSignInAsync(username, password, isPersistent: false, lockoutOnFailure: false);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<Employee> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(HttpContext.User);
        }
    }
}