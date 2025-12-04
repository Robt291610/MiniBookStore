using System;
using System.ComponentModel.DataAnnotations;

namespace MiniBookStore.Models
{
    public class Libro
    {
        [Key]
        public int IdLibro { get; set; }

        [Required]
        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        public string Editorial { get; set; }

        public string FechaPublicacion { get; set; } 

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public int IdCategoria { get; set; }
        //public Categoria Categoria { get; set; }

        public string ImagenUrl { get; set; }  
    }
}
