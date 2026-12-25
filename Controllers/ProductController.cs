using System.Linq;
using System.Web.Mvc;
using LapTrinhWeb.Models;

namespace LapTrinhWeb.Controllers
{
    public class ProductController : Controller
    {
        private Entities db = new Entities();

        // GET: /Product
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var products = db.Products.ToList();
            return View(products);
        }

        // GET: /Product/Details/1
        public ActionResult Details(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var product = db.Products.FirstOrDefault(p => p.ProductID == id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }
    }
}
