using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("detail_paket_resep")]
    public class DetailPaketResep
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("paket_id")]
        public int PaketId { get; set; }

        [ForeignKey("PaketId")]
        public PaketMakanan? PaketMakanan { get; set; }

        [Column("resep_id")]
        public int ResepId { get; set; }

        [ForeignKey("ResepId")]
        public ResepBaku? ResepBaku { get; set; }

        [Column("jumlah_kebutuhan", TypeName = "decimal(18,3)")]
        public decimal JumlahKebutuhan { get; set; }
    }
}