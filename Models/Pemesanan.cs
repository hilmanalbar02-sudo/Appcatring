using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("pemesanan")]
    public class Pemesanan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("pelanggan_id")]
        public int PelangganId { get; set; }

        [ForeignKey("PelangganId")]
        public Pelanggan? Pelanggan { get; set; }

        [Column("tanggal_pesan")]
        public DateTime TanggalPesan { get; set; } = DateTime.Now;

        [Column("tanggal_pengiriman")]
        public DateTime TanggalPengiriman { get; set; }

        [Required]
        [Column("status_pesanan")]
        [StringLength(40)]
        public string StatusPesanan { get; set; } = "Menunggu";

        [Column("alamat_pengiriman", TypeName = "text")]
        public string AlamatPengiriman { get; set; } = string.Empty;

        [Column("catatan", TypeName = "text")]
        public string? Catatan { get; set; }

        public ICollection<DetailPemesanan> DetailPemesanans { get; set; } = new List<DetailPemesanan>();
        public Pengiriman? Pengiriman { get; set; }
    }
}