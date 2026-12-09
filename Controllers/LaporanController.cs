using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CaterinPro.Data;

namespace CaterinPro.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LaporanController : Controller
    {
        private readonly AppDbContext _context;

        public LaporanController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? tanggalMulai, DateTime? tanggalSelesai, string? status)
        {
            // Default filter: tanggal 1 bulan ini sampai akhir bulan ini (mencakup jadwal kirim ke depan)
            var awalBulan = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var akhirBulan = awalBulan.AddMonths(1).AddDays(-1);

            var mulai = tanggalMulai ?? awalBulan;
            var selesai = tanggalSelesai ?? akhirBulan;

            var query = _context.Pemesanans
                .Include(p => p.Pelanggan)
                .Include(p => p.DetailPemesanans)
                    .ThenInclude(d => d.PaketMakanan)
                .Where(p => p.TanggalPengiriman.Date >= mulai.Date && p.TanggalPengiriman.Date <= selesai.Date)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(p => p.StatusPesanan == status);
            }

            var daftarPesanan = await query
                .OrderByDescending(p => p.TanggalPengiriman)
                .ToListAsync();

            var pesananValid = daftarPesanan.Where(p => p.StatusPesanan != "Dibatalkan").ToList();
            ViewBag.TotalPendapatan = pesananValid.Sum(p => p.DetailPemesanans.Sum(d => d.Subtotal));
            ViewBag.TotalPorsi = pesananValid.Sum(p => p.DetailPemesanans.Sum(d => d.JumlahPesanan));
            ViewBag.TotalTransaksi = pesananValid.Count;

            var rekapPaket = pesananValid
                .SelectMany(p => p.DetailPemesanans)
                .GroupBy(d => d.PaketMakanan?.NamaPaket ?? "Paket Lainnya")
                .Select(g => new
                {
                    NamaPaket = g.Key,
                    TotalPorsi = g.Sum(x => x.JumlahPesanan),
                    TotalPendapatan = g.Sum(x => x.Subtotal)
                })
                .OrderByDescending(x => x.TotalPendapatan)
                .ToList();

            ViewBag.RekapPaket = rekapPaket;
            ViewBag.TanggalMulai = mulai.ToString("yyyy-MM-dd");
            ViewBag.TanggalSelesai = selesai.ToString("yyyy-MM-dd");
            ViewBag.StatusAktif = status;

            return View(daftarPesanan);
        }
    }
}