using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHoa.Models;
namespace WebBanHoa.Controllers
{
    public class DonhangController : Controller
    {
        // GET: Donhang
        private MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
        public ActionResult Index()
        {
            var orders = db.Orders.ToList(); // Hoặc lấy dữ liệu từ DB
            if (orders == null)
                orders = new List<Order>(); // Tránh null

            return View(orders);
        }
        [HttpPost]
        public ActionResult UpdateStatus(int id, string status)
        {
            var order = db.Orders.Find(id);
            if (order != null)
            {
                order.Status = status;
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public ActionResult Details(long id)
        {

            var order = db.Orders.FirstOrDefault(o => o.OrderId == id);
            if (order == null)
            {
                return HttpNotFound("Đơn hàng không tồn tại.");
            }

            // Lấy danh sách chi tiết đơn hàng
            var orderDetails = db.OrderDetails.Where(od => od.OrderId == id).ToList();

            // Truyền OrderDetails qua ViewBag
            ViewBag.OrderDetails = orderDetails;

            return View(order);
        }
    }
    
}