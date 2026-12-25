using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using LapTrinhWeb.Models;

namespace LapTrinhWeb.Controllers
{
    public class CartController : Controller
    {
        private Entities db = new Entities();

        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // GET: /Cart
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();
            ViewBag.TotalAmount = cart.Sum(c => c.Total);
            return View(cart);
        }

        // Thêm vào giỏ hàng
        public ActionResult AddToCart(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var product = db.Products.FirstOrDefault(p => p.ProductID == id);
            if (product != null)
            {
                var cart = GetCart();
                var item = cart.FirstOrDefault(c => c.ProductID == id);
                if (item != null)
                    item.Quantity++;
                else
                    cart.Add(new CartItem
                    {
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        Price = product.Price,
                        Quantity = 1
                    });
            }
            return RedirectToAction("Index");
        }

        // Gỡ bỏ sản phẩm khỏi giỏ hàng
        public ActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductID == id);
            if (item != null)
                cart.Remove(item);

            return RedirectToAction("Index");
        }

        // Thanh toán
        [HttpPost]
        public ActionResult Checkout()
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCart();
            if (cart.Count == 0)
                return RedirectToAction("Index");

            int userId = (int)Session["UserID"];
            var order = new Order
            {
                UserID = userId,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(c => c.Total)
            };
            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var item in cart)
            {
                var detail = new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };
                db.OrderDetails.Add(detail);
            }
            db.SaveChanges();

            // Xóa giỏ hàng sau khi thanh toán
            Session["Cart"] = null;

            return RedirectToAction("Invoice", new { id = order.OrderID });
        }

        // Màn hình hóa đơn
        public ActionResult Invoice(int id)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Login", "Account");

            var order = db.Orders.FirstOrDefault(o => o.OrderID == id);
            if (order == null)
                return HttpNotFound();

            var details = db.OrderDetails.Where(d => d.OrderID == id).ToList();
            ViewBag.Order = order;
            return View(details);
        }
    }
}
