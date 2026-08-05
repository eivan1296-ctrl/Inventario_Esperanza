using System;
using System.Linq;
using System.Web.Mvc;
using Inventario_Esperanza.Models; // Asegúrate de ajustar este namespace según tu DbContext

namespace Inventario_Esperanza.Controllers
{
    public class MovimientosController : Controller
    {
        // Reemplaza 'Model1' por el nombre exacto de tu DbContext de Entity Framework
        private Model1 db = new Model1();

        // GET: Movimientos
        public ActionResult Index()
        {
            // 1. Obtener la lista de movimientos ordenados por fecha más reciente
            var listaMovimientos = db.Movimientos
                                     .OrderByDescending(m => m.Fecha)
                                     .ToList();

            // 2. Calcular los totales para las tarjetas superiores
            // (Asumiendo que el tipo o la cantidad define si es entrada o salida)
            int entradasTotales = db.Movimientos
                                    .Where(m => m.TipoMovimiento == "entrada" || m.Cantidad > 0)
                                    .Sum(m => (int?)m.Cantidad) ?? 0;

            int salidasTotales = db.Movimientos
                                   .Where(m => m.TipoMovimiento == "salida" || m.Cantidad < 0)
                                   .Sum(m => (int?)m.Cantidad) ?? 0;

            // 3. Enviar los totales mediante ViewBag a la vista
            ViewBag.EntradasTotales = entradasTotales;
            ViewBag.SalidasTotales = Math.Abs(salidasTotales); // Math.Abs para quitar el signo negativo si ya lo trae

            return View(listaMovimientos);
        }

        // GET: Movimientos/Crear (Para el botón "+ Registrar movimiento")
        public ActionResult Crear()
        {
            ViewBag.ProductoId = new SelectList(db.Productos, "ProductoId", "Nombre");
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        // POST: Movimientos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(Movimiento movimiento)
        {
            if (ModelState.IsValid)
            {
                // 1. Asignar fecha actual si viene vacía
                movimiento.Fecha = DateTime.Now;

                // 2. Guardar en la base de datos
                db.Movimientos.Add(movimiento);
                db.SaveChanges(); // Aquí el Trigger de SQL actualizará el Stock de Productos automáticamente

                return RedirectToAction("Index");
            }

            // Si hubo un error, recargar la vista con el dropdown de productos
            ViewBag.ProductoId = new SelectList(db.Productos, "ProductoId", "Nombre", movimiento.ProductoId);
            return View(movimiento);
        }
    }
}