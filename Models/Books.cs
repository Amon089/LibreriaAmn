using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibreriaMVC.Models
{
    public class Libro
    {
        [Key]
        public int ID_Libro { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Autor { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Editorial { get; set; }

        [Column("Año_Publicacion")]
        public int? Anio_Publicacion { get; set; }

        [StringLength(50)]
        public string? Categoria { get; set; }

        public int Stock { get; set; } = 0;

        // Navigation property
        public virtual ICollection<Prestamo>? Prestamos { get; set; }
    }
}
