using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Data.Tables
{
    public class CompraDetalle
    {
        [Key]
        public int IdCompraDetalle { get; set; }

        [Required]
        public int IdCompra { get; set; }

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

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ImporteUnitario { get; set; }

        // Propiedades de Navegación Virtuales
        [ForeignKey("IdCompra")]
        public virtual Compra? Compra { get; set; }

        [ForeignKey("IdProducto")]
        public virtual Producto? Producto { get; set; }
    }
}