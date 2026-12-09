using CaterinPro.Data;
using CaterinPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaterinPro.Controllers
{
    [Authorize]
    public class PesananController : Controller
    {
        private readonly AppDbContext _context;

        public PesananController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var semua = await _context.Pemesanans
                .Include(p => p.Pelanggan)
                .Include(p => p.DetailPemesanans)
                    .ThenInclude(d => d.PaketMakanan)
                .Include(p => p.Pengiriman)
                    .ThenInclude(pg => pg!.Kurir)
                .OrderByDescending(p => p.TanggalPesan)
                .ToListAsync();

            ViewBag.CountSemua = semua.Count;
            ViewBag.CountMenunggu = semua.Count(p => p.StatusPesanan == "Menunggu");
            ViewBag.CountDiproses = semua.Count(p => p.StatusPesanan == "Dikonfirmasi" || p.StatusPesanan == "Disiapkan");
            ViewBag.CountDikirim = semua.Count(p => p.StatusPesanan == "Dikirim");
            ViewBag.CountSelesai = semua.Count(p => p.StatusPesanan == "Selesai");
            ViewBag.SelectedStatus = status ?? "Semua";
            ViewBag.DaftarKurir = await _context.Users.ToListAsync();

            var filtered = string.IsNullOrEmpty(status) || status == "Semua"
                ? semua
                : semua.Where(p => p.StatusPesanan == status).ToList();

            return View(filtered);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Pelanggans = await _context.Pelanggans.OrderBy(p => p.NamaPelanggan).ToListAsync();
            ViewBag.Pakets = await _context.PaketMakanans.OrderBy(m => m.NamaPaket).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int pelangganId, DateTime tanggalPengiriman, string alamatPengiriman, string? catatan, int paketId, int jumlahPesanan)
        {
            var paket = await _context.PaketMakanans.FindAsync(paketId);
            if (paket == null) return BadRequest("Paket makanan tidak ditemukan.");

            var pemesanan = new Pemesanan
            {
                PelangganId = pelangganId,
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
                        JumlahPesanan = jumlahPesanan,
                        Subtotal = paket.Harga * jumlahPesanan
                    }
                }
            };

            _context.Pemesanans.Add(pemesanan);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Pesanan #PM-{pemesanan.Id:D4} berhasil dicatat.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string statusPesanan)
        {
            var pemesanan = await _context.Pemesanans.FindAsync(id);
            if (pemesanan == null) return NotFound();

            pemesanan.StatusPesanan = statusPesanan;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Status pesanan #PM-{id:D4} diubah menjadi {statusPesanan}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SimpanPengiriman(int pemesananId, int? kurirId, string statusPengiriman)
        {
            var pemesanan = await _context.Pemesanans
                .Include(p => p.Pengiriman)
                .FirstOrDefaultAsync(p => p.Id == pemesananId);

            if (pemesanan == null) return NotFound();

            if (pemesanan.Pengiriman == null)
            {
                pemesanan.Pengiriman = new Pengiriman
                {
                    PemesananId = pemesananId,
                    KurirId = kurirId,
                    NoSuratJalan = $"SJ-{DateTime.Now:yyyyMMdd}-{pemesananId:D4}",
                    StatusPengiriman = statusPengiriman,
                    TanggalKirim = DateTime.Now
                };
                _context.Pengirimans.Add(pemesanan.Pengiriman);
            }
            else
            {
                pemesanan.Pengiriman.KurirId = kurirId;
                pemesanan.Pengiriman.StatusPengiriman = statusPengiriman;
                pemesanan.Pengiriman.TanggalKirim ??= DateTime.Now;
            }

            if (statusPengiriman == "Dalam Perjalanan") pemesanan.StatusPesanan = "Dikirim";
            if (statusPengiriman == "Terkirim") pemesanan.StatusPesanan = "Selesai";

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Data pengiriman & Surat Jalan ({pemesanan.Pengiriman.NoSuratJalan}) berhasil disimpan.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> SuratJalan(int id)
        {
            var pemesanan = await _context.Pemesanans
                .Include(p => p.Pelanggan)
                .Include(p => p.DetailPemesanans)
                    .ThenInclude(d => d.PaketMakanan)
                .Include(p => p.Pengiriman)
                    .ThenInclude(pg => pg!.Kurir)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pemesanan == null) return NotFound();
            return View(pemesanan);
        }
    }
}