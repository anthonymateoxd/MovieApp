using System.ComponentModel.DataAnnotations;

namespace MovieApp.Models
{
    public class PeliculaValidation
    {
        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede exceder 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El género es obligatorio")]
        [StringLength(50, ErrorMessage = "El género no puede exceder 50 caracteres")]
        public string Genero { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2100")]
        public int Año { get; set; } = DateTime.Now.Year;

        [Range(0, 10, ErrorMessage = "La calificación debe estar entre 0 y 10")]
        public int Calificacion { get; set; } = 5;
    }
}
