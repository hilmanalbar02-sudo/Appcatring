using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaterinPro.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("nama")]
        [StringLength(100)]
        public string Nama { get; set; } = string.Empty;

        [Required]
        [Column("email")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Column("password")]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Column("role")]
        [StringLength(30)]
        public string Role { get; set; } = "Admin";

        [Column("no_telepon")]
        [StringLength(25)]
        public string? NoTelepon { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Pelanggan? Pelanggan { get; set; }
        public ICollection<Pengiriman> DaftarPengiriman { get; set; } = new List<Pengiriman>();
    }
}