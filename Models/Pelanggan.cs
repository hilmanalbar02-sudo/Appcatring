using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("pelanggan")]
    public class Pelanggan
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        [Column("nama_pelanggan")]
        [StringLength(120)]
        public string NamaPelanggan { get; set; } = string.Empty;

        [Column("alamat", TypeName = "text")]
        public string Alamat { get; set; } = string.Empty;

        [Column("no_telepon")]
        [StringLength(25)]
        public string NoTelepon { get; set; } = string.Empty;

        public ICollection<Pemesanan> DaftarPemesanan { get; set; } = new List<Pemesanan>();
    }
}