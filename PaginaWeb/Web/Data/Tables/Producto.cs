using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Web.Data.Tables
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(500)]
        public string Descripcion { get; set; }

        [Required]
        public decimal Precio { get; set; }

        public bool Activo { get; set; }
        
        public string? ImageUrl { get; set; }

        // Lista de cada producto (Ya que puede tener diferente stock, colores y talles)
        public List<ProductoVariante> Variantes { get; set; } = new List<ProductoVariante>();
    }
}