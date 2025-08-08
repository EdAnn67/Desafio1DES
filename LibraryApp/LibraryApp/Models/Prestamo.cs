using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryApp.Models
{
    public class Prestamo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Libro")]
        public int LibroId { get; set; }

        public Libro Libro { get; set; }

        [Required(ErrorMessage = "El nombre del estudiante es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [RegularExpression(@"^[a-zA-Z\sáéíóúÁÉÍÓÚñÑ]+$",
             ErrorMessage = "Solo letras y espacios permitidos")]
        public string Estudiante { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaPrestamo { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? FechaDevolucion { get; set; }
    }
}