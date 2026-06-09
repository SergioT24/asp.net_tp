using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Data.Tables
{
    public class ProductoVariante
    {
        [Key]
        public int IdVariante { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [ForeignKey("IdProducto")]
        public Producto Producto { get; set; }

        [Required]
        [MaxLength(30)]
        public string Color { get; set; }

        [Required]
        [MaxLength(10)]
        public string Talle { get; set; }

        [Required]
        public int Stock { get; set; }
    }
}