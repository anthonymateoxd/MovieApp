namespace MovieApp.Models
{
    public class Pelicula
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titulo { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public int Año { get; set; }
        public int Calificacion { get; set; }
        public bool EsFavorita { get; set; }
    }
}
