using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Web.Data.Tables;

namespace Web.Models 
{
    public class CarritoItem
    {
        [Key]
        public int IdCarritoItem { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public int IdProducto { get; set; }

        [Required]
        [StringLength(50)]
        public string Color { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Talle { get; set; } = string.Empty;

        [Required]
        public int Cantidad { get; set; }

        [ForeignKey("IdProducto")]
        public virtual Producto? Producto { get; set; }
    }
}