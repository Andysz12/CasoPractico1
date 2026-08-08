using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.AgregarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReservaPorId;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.LogicaDeNegocio.Reserva.AgregarReserva;
using CasoPractico1.LogicaDeNegocio.Reserva.ListarReserva;
using CasoPractico1.LogicaDeNegocio.Reserva.ListarReservaPorId;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace CasoPractico1.Controllers
{
    [Authorize(Roles = "Cliente")]
    public class ReservaController : Controller
    {
        private readonly IListarReservaLN _obtenerLaListaDeReservasLN;
        private readonly IListarReservaPorIdLN _obtenerLalistaReservaPorIdLN;
        private readonly IAgregarReservaLN _AgregarReservaLN;

        public ReservaController()
        {
            _obtenerLaListaDeReservasLN = new ListarReservaLN();
            _obtenerLalistaReservaPorIdLN = new ListarReservaPorIdLN();
            _AgregarReservaLN = new AgregarReservaLN();
        }

        public ActionResult Index()
        {
            List<HabitacionesDto> laListaDeHabitaciones =
                _obtenerLaListaDeReservasLN.Obtener();

            return View(laListaDeHabitaciones);
        }

        public ActionResult Details(int? idDeLaReservaABuscar)
        {
            if (!idDeLaReservaABuscar.HasValue)
            {
                TempData["Mensaje"] =
                    "Estimado usuario, no se ha encontrado la reserva, favor realice una.";

                return RedirectToAction("Index");
            }

            var laReservaEnBaseDeDatos =
                _obtenerLalistaReservaPorIdLN.Obtener(
                    idDeLaReservaABuscar.Value);

            if (laReservaEnBaseDeDatos == null)
            {
                TempData["Mensaje"] =
                    "Estimado usuario, no se ha encontrado la reserva, favor realice una.";

                return RedirectToAction("Index");
            }

            return View(laReservaEnBaseDeDatos);
        }

        [HttpGet]
        public ActionResult BuscarReservaAjax(int id)
        {
            try
            {
                var reserva =
                    _obtenerLalistaReservaPorIdLN.Obtener(id);

                if (reserva == null)
                {
                    return Json(
                        new
                        {
                            success = false,
                            mensaje = "Estimado usuario, no se ha encontrado la reserva, favor realice una."
                        },
                        JsonRequestBehavior.AllowGet);
                }

                string html =
                    RenderPartialViewToString(
                        "_DetalleReserva",
                        reserva);

                return Json(
                    new
                    {
                        success = true,
                        html = html
                    },
                    JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(
                    new
                    {
                        success = false,
                        mensaje = "Ocurrió un error al consultar la reserva: " + ex.Message
                    },
                    JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Create(
            int id_habitacion,
            decimal p_costoreserva,
            decimal p_costolimpieza)
        {
            var modelo = new ReservaAdministrativaDto
            {
                IdHabitacion = id_habitacion,
                CostoDeReserva = p_costoreserva,
                CostoDeLimpieza = p_costolimpieza
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(
            ReservaAdministrativaDto laReservaParaGuardar)
        {
            try
            {
                ModelState.Remove("MontoTotal");

                int cantidadDias =
                    (laReservaParaGuardar.FechaFinReserva.Date -
                     laReservaParaGuardar.FechaInicioReserva.Date).Days;

                if (cantidadDias <= 0)
                {
                    ModelState.AddModelError(
                        "FechaFinReserva",
                        "La fecha de fin debe ser posterior a la fecha de inicio.");
                }
                else
                {
                    laReservaParaGuardar.MontoTotal =
                        (cantidadDias * laReservaParaGuardar.CostoDeReserva)
                        + laReservaParaGuardar.CostoDeLimpieza;
                }

                if (!ModelState.IsValid)
                {
                    return View(laReservaParaGuardar);
                }

                int idReservaGenerada =
                    await _AgregarReservaLN.Agregar(
                        laReservaParaGuardar,
                        laReservaParaGuardar.IdHabitacion);

                if (idReservaGenerada > 0)
                {
                    TempData["Mensaje"] =
                        "La reserva se guardó correctamente.";

                    return RedirectToAction(
                        "Details",
                        new
                        {
                            idDeLaReservaABuscar = idReservaGenerada
                        });
                }

                ViewBag.Mensaje =
                    "No se pudo guardar la reserva.";

                return View(laReservaParaGuardar);
            }
            catch (Exception ex)
            {
                var error =
                    ex.InnerException?.InnerException?.Message
                    ?? ex.InnerException?.Message
                    ?? ex.Message;

                ViewBag.Mensaje =
                    "Error al guardar la reserva: " + error;

                System.Diagnostics.Debug.WriteLine(
                    ex.ToString());

                return View(laReservaParaGuardar);
            }
        }

        public ActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(
            int id,
            FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Delete(
            int id,
            FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        private string RenderPartialViewToString(
            string viewName,
            object model)
        {
            ViewData.Model = model;

            using (var sw = new StringWriter())
            {
                var viewResult =
                    ViewEngines.Engines.FindPartialView(
                        ControllerContext,
                        viewName);

                if (viewResult.View == null)
                {
                    throw new InvalidOperationException(
                        "No se encontró la vista parcial " + viewName);
                }

                var viewContext =
                    new ViewContext(
                        ControllerContext,
                        viewResult.View,
                        ViewData,
                        TempData,
                        sw);

                viewResult.View.Render(
                    viewContext,
                    sw);

                viewResult.ViewEngine.ReleaseView(
                    ControllerContext,
                    viewResult.View);

                return sw.GetStringBuilder().ToString();
            }
        }
    }
}