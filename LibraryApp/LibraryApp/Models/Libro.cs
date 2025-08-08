using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.RegularExpressions;

namespace LibraryApp.Models
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [RegularExpression(@"^[\w\sáéíóúÁÉÍÓÚñÑ.,;:¡!¿?()\-]+$",
             ErrorMessage = "Caracteres no permitidos en el título")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El autor es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [RegularExpression(@"^[a-zA-Z\sáéíóúÁÉÍÓÚñÑ.]+$",
             ErrorMessage = "Solo letras y espacios permitidos")]
        public string Autor { get; set; }

        public bool Disponible { get; set; } = true;

        public ICollection<Prestamo> Prestamos { get; set; }
    }
}