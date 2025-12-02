using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MTDMovies.Models;

namespace MTDMovies.Controllers
{
    public class AccountController : Controller
    {
        private MTDMovie db = new MTDMovie();
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }
        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Login model)
        {
            if (ModelState.IsValid)
            {
                string hash = ComputeSha256Hash(model.Password);
                var user = db.Users.FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == hash);
                if (user != null)
                {
                    // Lưu session + cookie
                    Session["UserToken"] = user.Token;
                    HttpCookie cookie = new HttpCookie("UserToken", user.Token) { HttpOnly = true };
                    Response.Cookies.Add(cookie);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                    return View(model);
                }
            }
            return View(model);
        }
        public ActionResult Register()
        {
            return View();

        }
        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Register model)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("", "Email đã tồn tại.");
                    return View(model);
                }

                // Hash password
                string hash = ComputeSha256Hash(model.Password);

                // Tạo token
                string token = Guid.NewGuid().ToString();

                var user = new User
                {
                    Email = model.Email,
                    Username = model.Username,
                    FullName = model.FullName,
                    PasswordHash = hash,
                    Token = token,
                    IDRole = 2 // 1=Admin, 2=User
                };

                db.Users.Add(user);
                db.SaveChanges();

                // Lưu session + cookie
                Session["UserToken"] = token;
                HttpCookie cookie = new HttpCookie("UserToken", token) { HttpOnly = true };
                Response.Cookies.Add(cookie);

                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(rawData);
                var builder = new System.Text.StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
        public ActionResult Logout()
        {
           Session.Clear();
            if (Request.Cookies["UserToken"] != null)
            {
                var cookie = new HttpCookie("UserToken")
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(cookie);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}