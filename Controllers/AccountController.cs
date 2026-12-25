using System.Linq;
using System.Web.Mvc;
using LapTrinhWeb.Models;

namespace LapTrinhWeb.Controllers
{
    public class AccountController : Controller
    {
        private Entities db = new Entities();

        // GET: /Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                Session["UserID"] = user.UserID;
                Session["Username"] = user.Username;
                Session["FullName"] = user.FullName;
                return RedirectToAction("Index", "Product");
            }
            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        // GET: /Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public ActionResult Register(User model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!";
                return View(model);
            }

            bool exists = db.Users.Any(u => u.Username == model.Username);
            if (exists)
            {
                ViewBag.Error = "Tên đăng nhập này đã tồn tại!";
                return View(model);
            }

            db.Users.Add(model);
            db.SaveChanges();

            TempData["Success"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
