using CaterinPro.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaterinPro.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hariIni = DateTime.Today;
            var awalBulan = new DateTime(hariIni.Year, hariIni.Month, 1);

            var semuaPemesanan = await _context.Pemesanans
                .Include(p => p.Pelanggan)
                .Include(p => p.DetailPemesanans)
                    .ThenInclude(d => d.PaketMakanan)
                .Include(p => p.Pengiriman)
                .OrderByDescending(p => p.TanggalPesan)
                .ToListAsync();

            var pesananBulanIni = semuaPemesanan.Where(p => p.TanggalPesan >= awalBulan).ToList();

            ViewBag.TotalPesananBulanIni = pesananBulanIni.Count;
            ViewBag.OmzetBulanIni = pesananBulanIni.SelectMany(p => p.DetailPemesanans).Sum(d => d.Subtotal);
            ViewBag.TotalPaketMenu = await _context.PaketMakanans.CountAsync();
            ViewBag.TotalPelanggan = await _context.Pelanggans.CountAsync();
            ViewBag.StokMenipis = await _context.ResepBakus.CountAsync(r => r.Stok <= 5);
            ViewBag.PesananAktif = semuaPemesanan.Count(p => p.StatusPesanan != "Selesai" && p.StatusPesanan != "Dibatalkan");

            var labelsBulan = new List<string>();
            var dataOmzetBulan = new List<decimal>();

            for (int i = 5; i >= 0; i--)
            {
                var target = hariIni.AddMonths(-i);
                var start = new DateTime(target.Year, target.Month, 1);
                var end = start.AddMonths(1);

                labelsBulan.Add(target.ToString("MMM yyyy"));
                var omzet = semuaPemesanan
                    .Where(p => p.TanggalPesan >= start && p.TanggalPesan < end)
                    .SelectMany(p => p.DetailPemesanans)
                    .Sum(d => d.Subtotal);
                dataOmzetBulan.Add(omzet);
            }

            ViewBag.LabelsBulan = labelsBulan;
            ViewBag.DataOmzetBulan = dataOmzetBulan;

            return View(semuaPemesanan.Take(6).ToList());
        }
    }
}