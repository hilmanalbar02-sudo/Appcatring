using CaterinPro.Data;
using CaterinPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaterinPro.Controllers
{
    [Authorize]
    public class PelangganController : Controller
    {
        private readonly AppDbContext _context;

        public PelangganController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, int? selectedId)
        {
            var semuaPelanggan = await _context.Pelanggans
                .Include(p => p.DaftarPemesanan)
                    .ThenInclude(pm => pm.DetailPemesanans)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            ViewBag.TotalPelanggan = semuaPelanggan.Count;
            ViewBag.TotalTransaksi = semuaPelanggan.Sum(p => p.DaftarPemesanan.Count);
            ViewBag.TotalOmzetPelanggan = semuaPelanggan
                .SelectMany(p => p.DaftarPemesanan)
                .SelectMany(pm => pm.DetailPemesanans)
                .Sum(d => d.Subtotal);

            var query = semuaPelanggan.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.NamaPelanggan.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                         p.NoTelepon.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var listTampil = query.ToList();
            ViewBag.Search = search;
            ViewBag.DetailPelanggan = selectedId.HasValue
                ? listTampil.FirstOrDefault(p => p.Id == selectedId.Value)
                : listTampil.FirstOrDefault();

            return View(listTampil);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pelanggan pelanggan)
        {
            _context.Pelanggans.Add(pelanggan);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Pelanggan \"{pelanggan.NamaPelanggan}\" berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }
    }
}