using MovieApp.Models;

namespace MovieApp.Services;

public class PeliculaService : IPeliculaService
{
    private readonly List<Pelicula> _peliculas = new();

    public void AgregarPelicula(Pelicula pelicula)
    {
        _peliculas.Add(pelicula);
    }

    public void AlternarFavorita(Guid id)
    {
        var pelicula = _peliculas.FirstOrDefault(p => p.Id == id);
        if (pelicula != null)
        {
            pelicula.EsFavorita = !pelicula.EsFavorita;
        }
    }

    public List<Pelicula> ObtenerTodas()
    {
        return _peliculas;
    }

    public List<Pelicula> ObtenerFiltradas(string? genero, int? calificacionMinima, bool soloFavoritas)
    {
        var query = _peliculas.AsEnumerable();

        if (!string.IsNullOrEmpty(genero))
        {
            query = query.Where(p => p.Genero.Contains(genero, StringComparison.OrdinalIgnoreCase));
        }

        if (calificacionMinima.HasValue)
        {
            query = query.Where(p => p.Calificacion >= calificacionMinima.Value);
        }

        if (soloFavoritas)
        {
            query = query.Where(p => p.EsFavorita);
        }

        return query.ToList();
    }

    public (int Total, int Favoritas, double PromedioCalificacion) ObtenerEstadisticas()
    {
        var total = _peliculas.Count;
        var favoritas = _peliculas.Count(p => p.EsFavorita);
        var promedio = _peliculas.Any() ? _peliculas.Average(p => p.Calificacion) : 0;

        return (total, favoritas, Math.Round(promedio, 1));
    }
}