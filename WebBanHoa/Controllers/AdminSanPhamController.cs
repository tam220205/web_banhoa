using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using WebBanHoa.Models;

namespace WebBanHoa.Controllers
{
    public class AdminSanPhamController : Controller
    {
        private MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
        
        // GET: AdminSanPham
        public ActionResult Index(string search, int page = 1, int pageSize = 5)
        {
            var sp = db.Flower_Products.AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                sp = sp.Where(x => x.Name.Contains(search));
            }

            sp = sp.OrderBy(x => x.FlowerId);

            // Tổng số bản ghi
            int totalRecord = sp.Count();

            // Lấy bản ghi cho trang hiện tại
            var items = sp.Skip((page - 1) * pageSize)
                          .Take(pageSize)
                          .ToList();

            // Truyền dữ liệu sang View
            ViewBag.TotalRecord = totalRecord;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Search = search;

            return View(items);
        }
        // ===================== THÊM SẢN PHẨM =====================
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "Name");
            ViewBag.SupplierId = new SelectList(db.Flower_Suppliers, "SupplierId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Flower_Product model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "Name");
                ViewBag.SupplierId = new SelectList(db.Flower_Suppliers, "SupplierId", "Name");
                return View(model);
            }

            db.Flower_Products.Add(model);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        // ===================== CHỈNH SỬA SẢN PHẨM =====================
        public ActionResult Edit(long id)
        {
            var sp = db.Flower_Products.Find(id);
            if (sp == null) return HttpNotFound();

            ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "Name", sp.CategoryId);
            ViewBag.SupplierId = new SelectList(db.Flower_Suppliers, "SupplierId", "Name", sp.SupplierId);

            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Flower_Product model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = new SelectList(db.Categories, "CategoryId", "Name", model.CategoryId);
                ViewBag.SupplierId = new SelectList(db.Flower_Suppliers, "SupplierId", "Name", model.SupplierId);
                return View(model);
            }

            var entity = db.Flower_Products.Find(model.FlowerId);
            if (entity == null) return HttpNotFound();

            // map fields (hoặc use db.Entry(entity).CurrentValues.SetValues(model) nếu an toàn)
            entity.Name = model.Name;
            entity.Price = model.Price;
            entity.Quantity = model.Quantity;
            entity.Descriptions = model.Descriptions;
            entity.ImageUrl = model.ImageUrl;
            entity.CategoryId = model.CategoryId;
            entity.SupplierId = model.SupplierId;

            db.SaveChanges();
            return RedirectToAction("Index");
        }
        // ===================== XÓA SẢN PHẨM =====================
        public ActionResult Delete(long? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest); // 400

            var product = db.Flower_Products.Find(id.Value);
            if (product == null)
                return HttpNotFound();

            return View(product); // show confirmation view
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirm(long id)
        {
            var product = db.Flower_Products.Find(id);
            if (product == null)
                return HttpNotFound();

            db.Flower_Products.Remove(product);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // ===================== XEM CHI TIẾT SẢN PHẨM =====================
        public ActionResult Details(long? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var product = db.Flower_Products
                            .Include("Category")
                            .Include("Supplier") 
                            .FirstOrDefault(x => x.FlowerId == id);

            if (product == null)
                return HttpNotFound();

            return View(product);
        }


        //khóa quyền truy cập nếu không phải admin
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["USER"] == null ||
                Session["ROLE"] == null ||
                Session["ROLE"].ToString() != "Admin")
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(
                        new { controller = "Account", action = "Login" }
                    )
                );
                return;
            }

            base.OnActionExecuting(filterContext);
        }


    }
}