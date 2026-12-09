using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("resep_baku")]
    public class ResepBaku
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("nama_bahan")]
        [StringLength(120)]
        public string NamaBahan { get; set; } = string.Empty;

        [Required]
        [Column("satuan")]
        [StringLength(30)]
        public string Satuan { get; set; } = "kg";

        [Column("stok", TypeName = "decimal(18,2)")]
        public decimal Stok { get; set; }

        public ICollection<DetailPaketResep> DetailPaketReseps { get; set; } = new List<DetailPaketResep>();
    }
}