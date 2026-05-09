using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHoa.Models;

namespace WebBanHoa.Controllers
{
    public class ThanhToanController : Controller
    {
        private MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
        // GET: ThanhToan
        public ActionResult Index()
        {
            return View();
        }
        // GET: Checkout
        public ActionResult Checkout()
        {
            var cart = CartManager.GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "GioHang");

            return View();
        }
        // POST: Checkout
        [HttpPost]
        public ActionResult Checkout(string fullname, string phone, string email, string address)
        {
            var cart = CartManager.GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "GioHang");
            //Tạo customer
            var customer = new Customer
            {
                FullName = fullname,
                Phone = phone,
                Email = email,
                Address = address
            };

            db.Customers.Add(customer);
            try
            {
                db.SaveChanges();
            }
            //Đoạn này sử dụng để bắt lỗi validation khi lưu dữ liệu
            catch (DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"Property: {ve.PropertyName} Error: {ve.ErrorMessage}");
                    }
                }
                throw;
            }


            // Lưu đơn hàng
            var order = new Order
            {
                CustomerId = customer.CustomerId,
                CustomerName = fullname,
                Phone = phone,
                Email = email,
                Address = address,
                OrderDate = DateTime.Now,
                Total = cart.Sum(x => x.Product.Price * x.Quantity)
            };

            db.Orders.Add(order);
            try
            {
                db.SaveChanges();
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    foreach (var ve in eve.ValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"Property: {ve.PropertyName} Error: {ve.ErrorMessage}");
                    }
                }
                throw;
            }

            // Lưu chi tiết đơn hàng
            foreach (var item in cart)
            {
                var flower = db.Flower_Products.FirstOrDefault(f => f.FlowerId == item.Product.FlowerId);

                if (flower == null)
                    continue;

                // Kiểm tra tồn kho
                if (flower.Quantity < item.Quantity)
                {
                    ModelState.AddModelError("Quantity", $"Sản phẩm {flower.Name} không đủ số lượng");
                    return View();
                }

                // Trừ số lượng tồn
                flower.Quantity -= item.Quantity;

                var detail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    FlowerId = item.Product.FlowerId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                };

                db.OrderDetails.Add(detail);
            }

            db.SaveChanges();

            // Xóa giỏ hàng
            CartManager.GetCart().Clear();

            return RedirectToAction("Success");
        }
        public ActionResult Success()
        {
            return View();
        }
    }
}