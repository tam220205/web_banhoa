using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanHoa.Models;

namespace WebBanHoa.Controllers
{
    public class AccountController : Controller
    {
        private MyFlowerCompanydbConText db = new MyFlowerCompanydbConText();
        // GET: Account
        //-------------------------------Đăng ký tài khoản--------------------------------//
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(UserAccount model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var exist = db.UserAccounts
                          .FirstOrDefault(x => x.Username == model.Username);

            if (exist != null)
            {
                ModelState.AddModelError("", "Tài khoản đã tồn tại");
                return View(model);
            }

            model.Role = "User"; // mặc định là User

            db.UserAccounts.Add(model);
            db.SaveChanges();

            return RedirectToAction("Login");
        }
        //-------------------------------Đăng nhập tài khoản--------------------------------//

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(UserAccount model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = db.UserAccounts.FirstOrDefault(x =>
                x.Username == model.Username &&
                x.PasswordHash == model.PasswordHash
            );

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View(model);
            }

            // TẠO SESSION
            Session["USER"] = user;
            Session["ROLE"] = user.Role;
            Session["USERNAME"] = user.Username;

            return RedirectToAction("Index", "Home");
        }
        //-------------------------------Đăng xuất tài khoản--------------------------------//
        public ActionResult Logout()
        {
            Session.Remove("USER");
            Session.Remove("USERNAME");
            Session.Remove("ROLE");
            CartManager.Clear();
            return RedirectToAction("Index", "Home");
        }


    }
}