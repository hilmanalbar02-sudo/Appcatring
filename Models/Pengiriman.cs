using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("pengiriman")]
    public class Pengiriman
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("pemesanan_id")]
        public int PemesananId { get; set; }

        [ForeignKey("PemesananId")]
        public Pemesanan? Pemesanan { get; set; }

        [Column("kurir_id")]
        public int? KurirId { get; set; }

        [ForeignKey("KurirId")]
        public User? Kurir { get; set; }

        [Required]
        [Column("no_surat_jalan")]
        [StringLength(50)]
        public string NoSuratJalan { get; set; } = string.Empty;

        [Required]
        [Column("status_pengiriman")]
        [StringLength(40)]
        public string StatusPengiriman { get; set; } = "Menunggu Kurir";

        [Column("tanggal_kirim")]
        public DateTime? TanggalKirim { get; set; }
    }
}