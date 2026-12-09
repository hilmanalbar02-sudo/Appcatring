using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("detail_pemesanan")]
    public class DetailPemesanan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("pemesanan_id")]
        public int PemesananId { get; set; }

        [ForeignKey("PemesananId")]
        public Pemesanan? Pemesanan { get; set; }

        [Column("paket_id")]
        public int PaketId { get; set; }

        [ForeignKey("PaketId")]
        public PaketMakanan? PaketMakanan { get; set; }

        [Column("jumlah_pesanan")]
        public int JumlahPesanan { get; set; }

        [Column("subtotal", TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
    }
}