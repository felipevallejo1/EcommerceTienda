using System.ComponentModel.DataAnnotations;

namespace CatalogoPeliculas.Models
{
    public class Pelicula
    {
        public int PeliculaId { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Genero { get; set; }
        public int Año { get; set; }
        public double Puntaje { get; set; }
        public string ImagenUrl { get; set; }
    }
}
