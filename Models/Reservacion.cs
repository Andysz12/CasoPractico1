using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico1.Models
{
    [Table("RESERVACIONES")]
    public class Reservacion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string NombreDeLaPersona { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Identificacion { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Telefono { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [StringLength(200)]
        public string Direccion { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoTotal { get; set; }

        [Required]
        public DateTime FechaInicioReserva { get; set; }

        [Required]
        public DateTime FechaFinReserva { get; set; }

        public DateTime FechaDeRegistro { get; set; }

        public int IdHabitacion { get; set; }

        [ForeignKey(nameof(IdHabitacion))]
        public Habitacion? Habitacion { get; set; }
    }
}