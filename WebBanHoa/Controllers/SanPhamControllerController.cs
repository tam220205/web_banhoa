using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHoa.Models;

namespace WebBanHoa.Controllers
{
    public class SanPhamController : Controller
    {
        private MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();

        // GET: /SanPham
        public ActionResult Index(int? categoryId)
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "Name", categoryId);

            var products = db.Flower_Products.AsQueryable();

            if (categoryId.HasValue)
                products = products.Where(x => x.CategoryId == categoryId);

            return View(products.ToList());
        }

        // GET: /SanPham/ChiTiet/5
        public ActionResult ChiTiet(long id)
        {
            var sp = db.Flower_Products.FirstOrDefault(x => x.FlowerId == id);
            if (sp == null) return HttpNotFound();
            return View(sp);
        }

        // GET: /SanPham/Search?keyword=...
        public ActionResult Search(string keyword)
        {
            // Nếu từ khóa rỗng thì quay về trang sản phẩm
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToAction("Index");
            }

            var result = db.Flower_Products
                .Where(x =>
                    x.Name.Contains(keyword) ||
                    x.Category.Name.Contains(keyword)
                )
                .ToList();
           
            ViewBag.Category = db.Categories.ToList();
            ViewBag.Keyword = keyword;

            return View(result);
        }


    }
}