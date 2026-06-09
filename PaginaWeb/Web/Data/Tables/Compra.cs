using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Data.Tables
{
    public class Compra
    {
        [Key]
        public int IdCompra { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public DateTime FechaCompra { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; } 

        [Required]
        [StringLength(50)]
        public string EstadoPago { get; set; } = "Pendiente"; 

        // Propiedades de Navegación Virtuales
        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }

        public virtual ICollection<CompraDetalle> Detalles { get; set; } = new List<CompraDetalle>();

        public Audit? Audit { get; set; }
    }
}