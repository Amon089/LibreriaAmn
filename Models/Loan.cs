using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibreriaMVC.Models
{
    public class Prestamo
    {
        [Key]
        public int ID_Prestamo { get; set; }

        [Required]
        public int ID_Usuario { get; set; }

        [Required]
        public int ID_Libro { get; set; }

        [Required]
        public DateTime Fecha_Salida { get; set; } = DateTime.Now;

        [Required]
        public DateTime Fecha_Vencimiento { get; set; }

        [Column("Fecha_Devoluvion")]
        public DateTime? Fecha_Devolucion { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        // Foreign Keys
        [ForeignKey("ID_Usuario")]
        public virtual Usuario? Usuario { get; set; }

        [ForeignKey("ID_Libro")]
        public virtual Libro? Libro { get; set; }
    }
}
