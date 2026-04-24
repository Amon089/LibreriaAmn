using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibreriaMVC.Models
{
    public class Usuario
    {
        [Key]
        public int ID_Usuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Direccion { get; set; }

        [Column("Fecha_Registro")]
        public DateTime Fecha_Registro { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Prestamo>? Prestamos { get; set; }
    }
}
