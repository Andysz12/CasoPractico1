using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CasoPractico1.Models
{
    [Table("HABITACIONES")]
    public class Habitacion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(7)]
        public string CodigoDeHabitacion { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string NombreDeHabitacion { get; set; } = string.Empty;

        [Required]
        public int CantidadDeHuespedesPermitidos { get; set; }

        [Required]
        public int CantidadDeCamas { get; set; }

        [Required]
        public int CantidadDeBanos { get; set; }

        [Required]
        [StringLength(10)]
        public string Ubicacion { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string EncargadoDeLimpieza { get; set; } = string.Empty;

        [Required]
        public int TipoDeHabitacion { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostoDeLimpieza { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CostoDeReserva { get; set; }

        public DateTime FechaDeRegistro { get; set; }

        public DateTime? FechaDeModificacion { get; set; }

        public bool? Estado { get; set; }

        public ICollection<Reservacion> Reservaciones { get; set; } = new List<Reservacion>();
    }
}