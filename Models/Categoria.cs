using System;
using System.Collections.Generic;
namespace ExamenPOO_20252100084.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string? Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public List<Producto>? Productos { get; set; }
    }
}