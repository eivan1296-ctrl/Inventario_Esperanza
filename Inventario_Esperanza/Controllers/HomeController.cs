using Inventario_Esperanza.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Inventario_Esperanza.Controllers
{
    public class HomeController : Controller
    {
        private Model1 db = new Model1();
        public ActionResult Index()
        {
            if (Session["UsuarioLogueado"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Productos()
        {
            //Si se esta validando la sesion
            if (Session["UsuarioLogueado"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
        public ActionResult Alertas()
        {
            var productosBajoStock = db.Productos
                .Where(p => p.Stock <= p.StockMinimo)
                .ToList();

            // Le pasamos la ruta explícita a la vista de Alertas y la lista de productos
            return View("~/Views/Alertas/Index.cshtml", productosBajoStock);
        }
        public ActionResult Movimientos()
        {
            // Redirige automáticamente al controlador correcto: MovimientosController -> Index()
            return RedirectToAction("Index", "Movimientos");
        }
    }
}