using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CaterinPro.Data;
using CaterinPro.Models;

namespace CaterinPro.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return User.IsInRole("Admin")
                    ? RedirectToAction("Index", "Home")
                    : RedirectToAction("Index", "Katalog");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe = false, string? returnUrl = null)
        {
            var user = await _context.Users
                .Include(u => u.Pelanggan)
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Email atau kata sandi tidak sesuai.";
                ViewBag.Email = email;
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Nama),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            if (user.Pelanggan != null)
            {
                claims.Add(new Claim("PelangganId", user.Pelanggan.Id.ToString()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = rememberMe }
            );

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            if (user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                return RedirectToAction("Index", "Home");

            return RedirectToAction("Index", "Katalog");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string nama, string email, string noTelepon, string alamat, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Konfirmasi kata sandi tidak cocok.";
                return View();
            }

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ViewBag.Error = "Email sudah terdaftar. Silakan masuk menggunakan akun Anda.";
                return View();
            }

            var userBaru = new User
            {
                Nama = nama,
                Email = email,
                NoTelepon = noTelepon,
                Password = password,
                Role = "Pelanggan",
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(userBaru);
            await _context.SaveChangesAsync();

            var profilPelanggan = new Pelanggan
            {
                UserId = userBaru.Id,
                NamaPelanggan = nama,
                NoTelepon = noTelepon,
                Alamat = alamat
            };

            _context.Pelanggans.Add(profilPelanggan);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Pendaftaran berhasil! Silakan masuk menggunakan akun baru Anda.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return RedirectToAction("Login");
        }
    }
}