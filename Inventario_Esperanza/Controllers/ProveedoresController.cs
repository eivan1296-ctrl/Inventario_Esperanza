using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; // Necesario para usar .Include()
using Inventario_Esperanza.Models; // Ajusta este namespace según la carpeta donde esté tu DbContext y Proveedores

namespace Inventario_Esperanza.Controllers
{
    public class ProveedoresController : Controller
    {
        // Instancia de tu DbContext (revisa cuál es el nombre exacto de tu clase de BD)
        private Model1 db = new Model1();

        // GET: Proveedores
        public ActionResult Index()
        {
            // Consultamos los proveedores trayendo también la Categoria relacionada
            var proveedores = db.Proveedores.Include(p => p.Categoria).ToList();

            // Pasamos la lista a la vista
            return View(proveedores);
        }

        // Es buena práctica liberar la conexión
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