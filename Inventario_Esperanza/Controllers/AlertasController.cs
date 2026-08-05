using Inventario_Esperanza.Models; // Tu carpeta de modelos
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Inventario_Esperanza.Controllers
{
    public class AlertasController : Controller
    {
        private Model1 db = new Model1(); // Tu conexión a la BD

        // GET: Alertas
        public ActionResult Index()
        {
            // Consultamos la BD
            var productosBajoStock = db.Productos
                .Where(p => p.Stock <= p.StockMinimo)
                .ToList();

            // Si por alguna razón devolviera null, le asignamos una lista vacía
            if (productosBajoStock == null)
            {
                productosBajoStock = new List<Producto>();
            }

            return View(productosBajoStock);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}