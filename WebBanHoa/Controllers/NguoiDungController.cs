using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHoa.Models;

namespace WebBanHoa.Controllers
{
    public class NguoiDungController : Controller
    {
        // GET: NguoiDung
        public ActionResult Index()
        {
            MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            List <UserAccount> users = db.UserAccounts.ToList();
            return View(users);
        }
        private bool IsAdmin()
        {
            return Session["ROLE"] != null && Session["ROLE"].ToString() == "Admin";
        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (id == null)
                return RedirectToAction("Index");

            MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
            UserAccount user = db.UserAccounts.FirstOrDefault(u => u.UserId == id);

            if (user == null)
                return HttpNotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(UserAccount model)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();

            UserAccount user = db.UserAccounts.Find(model.UserId);
            if (user == null)
                return HttpNotFound();

            user.Username = model.Username;

            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (id == null)
                return RedirectToAction("Index");

            MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
            UserAccount user = db.UserAccounts.Where(row => row.UserId == id).FirstOrDefault();

            if (user == null)
                return HttpNotFound();

            // Không cho xoá Admin
            if (user.Role == "Admin")
                return RedirectToAction("Index");

            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int userId)
        {
            if (Session["ROLE"] == null || Session["ROLE"].ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
            var user = db.UserAccounts.Find(userId);

            if (user == null)
                return HttpNotFound();

            // Không cho xoá Admin
            if (user.Role == "Admin")
                return RedirectToAction("Index");

            db.UserAccounts.Remove(user);
            db.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}