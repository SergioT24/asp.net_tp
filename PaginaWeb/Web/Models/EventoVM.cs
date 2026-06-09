using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class EventoVM
    {
        [Key]
        public int IdEvento { get; set; }

        [Required(ErrorMessage = "El nombre del evento es obligatorio")]
        [MaxLength(100)]
        public string NombreEvento { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime FechaEvento { get; set; }
    }
}