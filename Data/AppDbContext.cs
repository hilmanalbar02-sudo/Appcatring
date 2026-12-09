using CaterinPro.Models;
using Microsoft.EntityFrameworkCore;

namespace CaterinPro.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Pelanggan> Pelanggans { get; set; }
        public DbSet<PaketMakanan> PaketMakanans { get; set; }
        public DbSet<ResepBaku> ResepBakus { get; set; }
        public DbSet<DetailPaketResep> DetailPaketReseps { get; set; }
        public DbSet<Pemesanan> Pemesanans { get; set; }
        public DbSet<DetailPemesanan> DetailPemesanans { get; set; }
        public DbSet<Pengiriman> Pengirimans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pelanggan>()
                .HasOne(p => p.User)
                .WithOne(u => u.Pelanggan)
                .HasForeignKey<Pelanggan>(p => p.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Pengiriman>()
                .HasOne(pg => pg.Pemesanan)
                .WithOne(pm => pm.Pengiriman)
                .HasForeignKey<Pengiriman>(pg => pg.PemesananId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Pengiriman>()
                .HasOne(pg => pg.Kurir)
                .WithMany(u => u.DaftarPengiriman)
                .HasForeignKey(pg => pg.KurirId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}