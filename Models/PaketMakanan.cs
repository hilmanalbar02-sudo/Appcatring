using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("paket_makanan")]
    public class PaketMakanan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("nama_paket")]
        [StringLength(120)]
        public string NamaPaket { get; set; } = string.Empty;

        [Column("deskripsi", TypeName = "text")]
        public string Deskripsi { get; set; } = string.Empty;

        [Column("harga", TypeName = "decimal(18,2)")]
        public decimal Harga { get; set; }

        [Column("kategori")]
        [StringLength(50)]
        public string Kategori { get; set; } = "Nasi box";

        [Column("foto_url")]
        [StringLength(255)]
        public string? FotoUrl { get; set; }

        public ICollection<DetailPaketResep> DetailReseps { get; set; } = new List<DetailPaketResep>();
        public ICollection<DetailPemesanan> DetailPemesanans { get; set; } = new List<DetailPemesanan>();
    }
}