using System.Data.Entity; // Importante para usar .Include()
using System.Linq;
using System.Web.Mvc;
using Inventario_Esperanza.Models;

namespace Inventario_Esperanza.Controllers
{
    public class CategoriasController : Controller
    {
        private Model1 db = new Model1(); // Reemplaza con tu DbContext

        // GET: Categorias
        public ActionResult Index()
        {
            // Incluimos los productos asociados a cada categoría
            var categorias = db.Categorias.Include(c => c.Productos).ToList();
            return View(categorias);
        }

        // POST: Categorias/Create
        [HttpPost]
        public ActionResult Create(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                db.Categorias.Add(categoria);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            var categorias = db.Categorias.Include(c => c.Productos).ToList();
            return View("Index", categorias);
        }
    }
}