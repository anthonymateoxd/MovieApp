using MovieApp.Models;

namespace MovieApp.Services
{
    public interface IPeliculaService
    {
        void AgregarPelicula(Pelicula pelicula);
        void AlternarFavorita(Guid id);
        List<Pelicula> ObtenerTodas();
        List<Pelicula> ObtenerFiltradas(string? genero, int? calificacionMinima, bool soloFavoritas);
        (int Total, int Favoritas, double PromedioCalificacion) ObtenerEstadisticas();
    }
}
