using CasoPractico1.Data;
using CasoPractico1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CasoPractico1.Controllers
{
    public class ReservacionesController : Controller
    {
        private readonly HotelContext _context;

        public ReservacionesController(HotelContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Historial(int idHabitacion)
        {
            var lista = await _context.Reservaciones
                .Include(r => r.Habitacion)
                .Where(r => r.IdHabitacion == idHabitacion)
                .ToListAsync();

            ViewBag.IdHabitacion = idHabitacion;

            return View(lista);
        }

        public async Task<IActionResult> Create(int idHabitacion)
        {
            var habitacion = await _context.Habitaciones.FindAsync(idHabitacion);

            if (habitacion == null)
                return NotFound();

            var reservacion = new Reservacion
            {
                IdHabitacion = habitacion.Id,
                FechaNacimiento = DateTime.Today,
                FechaInicioReserva = DateTime.Today,
                FechaFinReserva = DateTime.Today.AddDays(1)
            };

            return View(reservacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reservacion reservacion)
        {
            if (!ModelState.IsValid)
                return View(reservacion);

            var habitacion = await _context.Habitaciones
                .FirstOrDefaultAsync(h => h.Id == reservacion.IdHabitacion);

            if (habitacion == null)
                return NotFound();

            if (habitacion.Estado != true)
            {
                ModelState.AddModelError("", "La habitación se encuentra inactiva.");
                return View(reservacion);
            }

            if (reservacion.FechaFinReserva <= reservacion.FechaInicioReserva)
            {
                ModelState.AddModelError("", "La fecha final debe ser mayor que la fecha inicial.");
                return View(reservacion);
            }

            bool existeReservacion = await _context.Reservaciones.AnyAsync(r =>
                r.IdHabitacion == reservacion.IdHabitacion &&
                reservacion.FechaInicioReserva < r.FechaFinReserva &&
                reservacion.FechaFinReserva > r.FechaInicioReserva);

            if (existeReservacion)
            {
                ModelState.AddModelError("", "La habitación ya se encuentra reservada para esas fechas.");
                return View(reservacion);
            }

            reservacion.FechaDeRegistro = DateTime.Now;

            int dias = (reservacion.FechaFinReserva - reservacion.FechaInicioReserva).Days;

            reservacion.MontoTotal =
                (dias * habitacion.CostoDeReserva) +
                habitacion.CostoDeLimpieza;

            _context.Reservaciones.Add(reservacion);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = reservacion.Id });
        }

        public async Task<IActionResult> Details(int id)
        {
            var reservacion = await _context.Reservaciones
                .Include(r => r.Habitacion)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservacion == null)
                return NotFound();

            return View(reservacion);
        }

        public IActionResult Buscar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Buscar(int id)
        {
            var reservacion = await _context.Reservaciones
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservacion == null)
            {
                TempData["Mensaje"] = "Estimado usuario, no se ha encontrado la reservación, favor realice una.";
                return RedirectToAction("Index", "Habitaciones");
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}