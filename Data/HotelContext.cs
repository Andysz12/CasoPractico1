using CasoPractico1.Models;
using Microsoft.EntityFrameworkCore;

namespace CasoPractico1.Data
{
    public class HotelContext : DbContext
    {
        public HotelContext(DbContextOptions<HotelContext> options)
            : base(options)
        {
        }

        public DbSet<Habitacion> Habitaciones { get; set; }

        public DbSet<Reservacion> Reservaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Habitacion>()
                .HasMany(h => h.Reservaciones)
                .WithOne(r => r.Habitacion)
                .HasForeignKey(r => r.IdHabitacion)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}