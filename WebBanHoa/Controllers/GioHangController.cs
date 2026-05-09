using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHoa.Models;

namespace WebBanHoa.Controllers
{
    public class GioHangController : Controller
    {
        private MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();

        // GET: GioHang
        public ActionResult Index()
        {
            var cart = CartManager.GetCart();
            ViewBag.Total = CartManager.GetTotal();
            return View(cart);
        }

        // ADD TO CART
        public ActionResult AddToCart(int id)
        {
            // CHƯA ĐĂNG NHẬP THÌ ÉP ĐĂNG NHẬP
            if (Session["USER"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var product = db.Flower_Products.Find(id);
            if (product != null)
            {
                CartManager.AddToCart(product);
            }

            return RedirectToAction("Index");
        }

        // REMOVE ITEM
        public ActionResult Remove(int id)
        {
            CartManager.Remove(id);
            return RedirectToAction("Index");
        }
        public ActionResult Increase(long id)
        {
            CartManager.Add(id, 1); // tăng 1
            return RedirectToAction("Index");
        }

        public ActionResult Decrease(long id)
        {
            CartManager.Add(id, -1); // giảm 1
            return RedirectToAction("Index");
        }
        public ActionResult UpdateQuantity(long id, int qty)
        {
            CartManager.SetQuantity(id, qty);
            return RedirectToAction("Index");
        }
        //// CHECKOUT
        //public ActionResult Checkout()
        //{
        //    // CHƯA ĐĂNG NHẬP → BẮT ĐĂNG NHẬP
        //    if (Session["USER"] == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    var user = (UserAccount)Session["USER"];

        //    var customer = db.Customers
        //        .FirstOrDefault(x => x.UserAccountId == user.UserId);

        //    // Nếu chưa có Customer (trường hợp cũ)
        //    if (customer == null)
        //    {
        //        customer = new Customer
        //        {
        //            UserAccountId = user.UserId
        //        };
        //        db.Customers.Add(customer);
        //        db.SaveChanges();
        //    }

        //    return View(customer);
        //}
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Checkout(Customer model)
        //{
        //    if (Session["USER"] == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    var user = (UserAccount)Session["USER"];

        //    var customer = db.Customers
        //        .FirstOrDefault(x => x.UserAccountId == user.UserId);

        //    if (customer == null)
        //        return HttpNotFound();

        //    customer.FullName = model.FullName;
        //    customer.Phone = model.Phone;
        //    customer.Email = model.Email;
        //    customer.Address = model.Address;

        //    db.SaveChanges();

        //    //  XÓA GIỎ HÀNG
        //    CartManager.Clear();

        //    return RedirectToAction("Success");
        //}


    }
}