using CaterinPro.Data;
using CaterinPro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CaterinPro.Controllers
{
    [Authorize]
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MenuController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index(string? kategori, string? search, string? sort)
        {
            var semuaPaket = await _context.PaketMakanans
                .Include(p => p.DetailReseps)
                    .ThenInclude(dr => dr.ResepBaku)
                .ToListAsync();

            ViewBag.TotalPaket = semuaPaket.Count;
            ViewBag.JumlahKategori = semuaPaket.Select(m => m.Kategori).Distinct().Count();
            ViewBag.RataRataHarga = semuaPaket.Any() ? semuaPaket.Average(m => m.Harga) : 0m;
            ViewBag.PaketDenganResep = semuaPaket.Count(m => m.DetailReseps.Any());

            ViewBag.CountSemua = semuaPaket.Count;
            ViewBag.CountNasiBox = semuaPaket.Count(m => m.Kategori == "Nasi box");
            ViewBag.CountPrasmanan = semuaPaket.Count(m => m.Kategori == "Prasmanan");
            ViewBag.CountSnackBox = semuaPaket.Count(m => m.Kategori == "Snack box");
            ViewBag.CountTumpeng = semuaPaket.Count(m => m.Kategori == "Tumpeng");

            var query = semuaPaket.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(kategori) && kategori != "Semua")
            {
                query = query.Where(m => m.Kategori.Equals(kategori, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(m => m.NamaPaket.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                         m.Deskripsi.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            query = sort switch
            {
                "termurah" => query.OrderBy(m => m.Harga),
                "termahal" => query.OrderByDescending(m => m.Harga),
                _ => query.OrderByDescending(m => m.Id)
            };

            ViewBag.SelectedKategori = kategori ?? "Semua";
            ViewBag.Search = search;
            ViewBag.Sort = sort ?? "terbaru";

            return View(query.ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaketMakanan paket, IFormFile? fotoFile)
        {
            if (fotoFile != null && fotoFile.Length > 0)
            {
                paket.FotoUrl = await SimpanFotoAsync(fotoFile);
            }

            _context.PaketMakanans.Add(paket);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Paket \"{paket.NamaPaket}\" berhasil ditambahkan.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PaketMakanan paket, IFormFile? fotoFile)
        {
            var existing = await _context.PaketMakanans.FindAsync(paket.Id);
            if (existing == null) return NotFound();

            existing.NamaPaket = paket.NamaPaket;
            existing.Kategori = paket.Kategori;
            existing.Deskripsi = paket.Deskripsi;
            existing.Harga = paket.Harga;

            if (fotoFile != null && fotoFile.Length > 0)
            {
                HapusFileFotoLama(existing.FotoUrl);
                existing.FotoUrl = await SimpanFotoAsync(fotoFile);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Paket \"{existing.NamaPaket}\" berhasil diperbarui.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var paket = await _context.PaketMakanans.FindAsync(id);
            if (paket == null) return NotFound();

            bool sudahDipesan = await _context.DetailPemesanans.AnyAsync(d => d.PaketId == id);
            if (sudahDipesan)
            {
                TempData["Error"] = $"Paket \"{paket.NamaPaket}\" tidak dapat dihapus karena sudah tercatat dalam transaksi pemesanan.";
                return RedirectToAction(nameof(Index));
            }

            HapusFileFotoLama(paket.FotoUrl);
            _context.PaketMakanans.Remove(paket);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Paket \"{paket.NamaPaket}\" berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<string> SimpanFotoAsync(IFormFile file)
        {
            var folderPath = Path.Combine(_env.WebRootPath, "images", "menu");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return $"/images/menu/{fileName}";
        }

        private void HapusFileFotoLama(string? fotoUrl)
        {
            if (string.IsNullOrEmpty(fotoUrl) || !fotoUrl.StartsWith("/images/menu/")) return;
            var fullPath = Path.Combine(_env.WebRootPath, fotoUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
        }
    }
}