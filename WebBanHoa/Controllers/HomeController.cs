using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHoa.Models;

namespace WebBanHoa.Controllers
{
    public class HomeController : Controller
    {
        private MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();

        public ActionResult Index()
        {
            var hotProducts = db.Flower_Products.Take(8).ToList(); // lấy 8 sản phẩm nổi bật
            ViewBag.lcate = db.Categories.ToList();
            return View(hotProducts);
        }
        // Giới thiệu
        public ActionResult About()
        {
            return View();
        }

        // Liên hệ (GET)
        [HttpGet]
        public ActionResult Contact()
        {
            return View();
        }

        // Liên hệ (POST - demo)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(string name, string email, string message)
        {
            ViewBag.Success = "Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi sớm.";
            return View();
        }
    }
}