using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SPEEDYPHONEFIX.v2.Application.DTOs.Auth;
using SPEEDYPHONEFIX.v2.Domain.Entities;
using SPEEDYPHONEFIX.v2.Infrastructure.Data;

namespace SPEEDYPHONEFIX.v2.Controllers.Admin
{
    [Route("admin")]
    public class AdminAuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminAuthController(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        [HttpGet("")]
        [AllowAnonymous]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "AdminDashboard");
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpGet("login")]
        [AllowAnonymous]
        public IActionResult Login([FromQuery] string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
            {
                return RedirectToAction("Index", "AdminDashboard");
            }

            var model = new AdminLoginDto
            {
                ReturnUrl = returnUrl
            };

            return View("~/Views/Admin/Auth/Login.cshtml", model);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Auth/Login.cshtml", dto);
            }

            var admin = await _context.AdminUsers.FirstOrDefaultAsync(u => u.Email == dto.Email.Trim());

            if (admin == null || !BCrypt.Net.BCrypt.Verify(dto.Password, admin.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid email address or password.");
                return View("~/Views/Admin/Auth/Login.cshtml", dto);
            }

            // Create Authentication Claims
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new Claim(ClaimTypes.Name, admin.Email),
                new Claim(ClaimTypes.Email, admin.Email),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = false, // Strictly false: Cookie dies when browser closes
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30), // Short strict lifespan
                IssuedUtc = DateTimeOffset.UtcNow
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

            if (!string.IsNullOrWhiteSpace(dto.ReturnUrl) && Url.IsLocalUrl(dto.ReturnUrl))
            {
                return Redirect(dto.ReturnUrl);
            }

            return RedirectToAction("Index", "AdminDashboard");
        }

        [HttpGet("change-password")]
        [Authorize(Roles = "Admin")]
        public IActionResult ChangePassword()
        {
            return View("~/Views/Admin/Auth/ChangePassword.cshtml", new ChangePasswordDto());
        }

        [HttpPost("change-password")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Auth/ChangePassword.cshtml", model);
            }

            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var emailClaim = User.FindFirst(ClaimTypes.Email)?.Value;

            AdminUser? admin = null;
            if (int.TryParse(idClaim, out int adminId))
            {
                admin = await _context.AdminUsers.FirstOrDefaultAsync(u => u.Id == adminId);
            }
            else if (!string.IsNullOrEmpty(emailClaim))
            {
                admin = await _context.AdminUsers.FirstOrDefaultAsync(u => u.Email == emailClaim);
            }

            if (admin == null)
            {
                return RedirectToAction(nameof(Logout));
            }

            if (!BCrypt.Net.BCrypt.Verify(model.CurrentPassword, admin.PasswordHash))
            {
                ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is incorrect.");
                return View("~/Views/Admin/Auth/ChangePassword.cshtml", model);
            }

            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Password has been updated successfully.";
            return RedirectToAction("Index", "AdminDashboard");
        }

        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet("access-denied")]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View("~/Views/Admin/Auth/AccessDenied.cshtml");
        }
    }
}
