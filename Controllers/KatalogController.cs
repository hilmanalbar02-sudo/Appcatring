using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CaterinPro.Data;
using CaterinPro.Models;

namespace CaterinPro.Controllers
{
    [Authorize(Roles = "Pelanggan")]
    public class KatalogController : Controller
    {
        private readonly AppDbContext _context;

        public KatalogController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? kategori = null)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out int userId))
            {
                var pelanggan = await _context.Pelanggans.FirstOrDefaultAsync(p => p.UserId == userId);
                ViewBag.AlamatDefault = pelanggan?.Alamat ?? "";
            }

            var query = _context.PaketMakanans.AsQueryable();

            if (!string.IsNullOrEmpty(kategori))
            {
                query = query.Where(p => p.Kategori == kategori);
            }

            ViewBag.KategoriAktif = kategori;
            ViewBag.DaftarKategori = await _context.PaketMakanans
                .Select(p => p.Kategori)
                .Distinct()
                .ToListAsync();

            var daftarPaket = await query.ToListAsync();
            return View(daftarPaket);
        }

        [HttpPost]
        public async Task<IActionResult> BuatPesanan(int paketMakananId, int jumlahPorsi, DateTime tanggalPengiriman, string alamatPengiriman, string? catatan)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return RedirectToAction("Login", "Account");

            var pelanggan = await _context.Pelanggans.FirstOrDefaultAsync(p => p.UserId == userId);
            var paket = await _context.PaketMakanans.FindAsync(paketMakananId);

            if (pelanggan == null || paket == null)
                return NotFound();

            var pesananBaru = new Pemesanan
            {
                PelangganId = pelanggan.Id,
                TanggalPesan = DateTime.Now,
                TanggalPengiriman = tanggalPengiriman,
                StatusPesanan = "Menunggu",
                AlamatPengiriman = alamatPengiriman,
                Catatan = catatan,
                DetailPemesanans = new List<DetailPemesanan>
                {
                    new DetailPemesanan
                    {
                        PaketId = paket.Id,
                        JumlahPesanan = jumlahPorsi,
                        Subtotal = paket.Harga * jumlahPorsi
                    }
                }
            };

            _context.Pemesanans.Add(pesananBaru);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Pesanan {paket.NamaPaket} ({jumlahPorsi} porsi) berhasil dibuat!";
            return RedirectToAction("PesananSaya");
        }

        public async Task<IActionResult> PesananSaya()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdStr, out int userId);

            var pelanggan = await _context.Pelanggans.FirstOrDefaultAsync(p => p.UserId == userId);
            if (pelanggan == null)
                return View(new List<Pemesanan>());

            var riwayat = await _context.Pemesanans
                .Include(p => p.DetailPemesanans)
                    .ThenInclude(d => d.PaketMakanan)
                .Where(p => p.PelangganId == pelanggan.Id)
                .OrderByDescending(p => p.TanggalPesan)
                .ToListAsync();

            return View(riwayat);
        }
    }
}