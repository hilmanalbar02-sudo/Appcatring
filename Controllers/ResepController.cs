using CaterinPro.Data;
using CaterinPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaterinPro.Controllers
{
    [Authorize]
    public class ResepController : Controller
    {
        private readonly AppDbContext _context;

        public ResepController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? tanggalKirim)
        {
            var targetTanggal = (tanggalKirim ?? DateTime.Today.AddDays(1)).Date;
            ViewBag.TargetTanggal = targetTanggal;

            var daftarBahan = await _context.ResepBakus
                .OrderBy(r => r.NamaBahan)
                .ToListAsync();

            var pesananTarget = await _context.Pemesanans
                .Include(p => p.DetailPemesanans)
                    .ThenInclude(dp => dp.PaketMakanan!)
                        .ThenInclude(pm => pm.DetailReseps)
                            .ThenInclude(dpr => dpr.ResepBaku)
                .Where(p => p.TanggalPengiriman.Date == targetTanggal && p.StatusPesanan != "Dibatalkan")
                .ToListAsync();

            var rekapKebutuhan = pesananTarget
                .SelectMany(p => p.DetailPemesanans)
                .SelectMany(dp => dp.PaketMakanan!.DetailReseps.Select(dr => new
                {
                    ResepId = dr.ResepId,
                    NamaBahan = dr.ResepBaku!.NamaBahan,
                    Satuan = dr.ResepBaku.Satuan,
                    StokGudang = dr.ResepBaku.Stok,
                    TotalButuh = dr.JumlahKebutuhan * dp.JumlahPesanan
                }))
                .GroupBy(x => new { x.ResepId, x.NamaBahan, x.Satuan, x.StokGudang })
                .Select(g => new RekapBahanViewModel
                {
                    NamaBahan = g.Key.NamaBahan,
                    Satuan = g.Key.Satuan,
                    TotalKebutuhan = g.Sum(i => i.TotalButuh),
                    StokTersedia = g.Key.StokGudang
                })
                .OrderBy(r => r.NamaBahan)
                .ToList();

            ViewBag.RekapKebutuhan = rekapKebutuhan;
            ViewBag.JumlahPesananTarget = pesananTarget.Count;

            return View(daftarBahan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBahan(ResepBaku bahan)
        {
            _context.ResepBakus.Add(bahan);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Bahan baku \"{bahan.NamaBahan}\" berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStok(int id, decimal stok)
        {
            var bahan = await _context.ResepBakus.FindAsync(id);
            if (bahan == null) return NotFound();

            bahan.Stok = stok;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Stok \"{bahan.NamaBahan}\" diperbarui menjadi {stok:N2} {bahan.Satuan}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBahan(int id)
        {
            var bahan = await _context.ResepBakus.FindAsync(id);
            if (bahan != null)
            {
                _context.ResepBakus.Remove(bahan);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Bahan baku \"{bahan.NamaBahan}\" dihapus.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Komposisi(int paketId)
        {
            var paket = await _context.PaketMakanans
                .Include(p => p.DetailReseps)
                    .ThenInclude(dr => dr.ResepBaku)
                .FirstOrDefaultAsync(p => p.Id == paketId);

            if (paket == null) return NotFound();

            ViewBag.SemuaBahan = await _context.ResepBakus.OrderBy(r => r.NamaBahan).ToListAsync();
            return View(paket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TambahKomposisi(int paketId, int resepId, decimal jumlahKebutuhan)
        {
            var existing = await _context.DetailPaketReseps
                .FirstOrDefaultAsync(d => d.PaketId == paketId && d.ResepId == resepId);

            if (existing != null)
            {
                existing.JumlahKebutuhan = jumlahKebutuhan;
            }
            else
            {
                _context.DetailPaketReseps.Add(new DetailPaketResep
                {
                    PaketId = paketId,
                    ResepId = resepId,
                    JumlahKebutuhan = jumlahKebutuhan
                });
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Takaran resep paket berhasil disimpan.";
            return RedirectToAction(nameof(Komposisi), new { paketId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HapusKomposisi(int id, int paketId)
        {
            var item = await _context.DetailPaketReseps.FindAsync(id);
            if (item != null)
            {
                _context.DetailPaketReseps.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Komposisi), new { paketId });
        }
    }

    public class RekapBahanViewModel
    {
        public string NamaBahan { get; set; } = string.Empty;
        public string Satuan { get; set; } = string.Empty;
        public decimal TotalKebutuhan { get; set; }
        public decimal StokTersedia { get; set; }
        public decimal KekuranganBelanja => TotalKebutuhan > StokTersedia ? TotalKebutuhan - StokTersedia : 0;
    }
}