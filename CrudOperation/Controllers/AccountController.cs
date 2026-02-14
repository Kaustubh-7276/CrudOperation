using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using CrudOperation.Data;
using CrudOperation.Helpers;
using CrudOperation.Models;

namespace CrudOperation.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db = new AppDbContext();

        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    ViewBag.Error = "Username and password are required.";
                    return View();
                }

                username = username.Trim();
                var user = _db.Users.FirstOrDefault(x => x.Username == username);

                if (user != null)
                {
                    var inputHash = PasswordHelper.Hash(password);
                    if (user.PasswordHash == inputHash)
                    {
                        var ticket = new FormsAuthenticationTicket(
                            1,
                            username,
                            DateTime.Now,
                            DateTime.Now.AddMinutes(60),
                            false,
                            user.Role ?? "User"
                        );

                        var encrypted = FormsAuthentication.Encrypt(ticket);
                        var cookie = new System.Web.HttpCookie(FormsAuthentication.FormsCookieName, encrypted);
                        Response.Cookies.Add(cookie);

                        return RedirectToAction("Index", "Home");
                    }
                }

                ViewBag.Error = "Invalid username or password.";
                return View();
            }
            catch (Exception)
            {
                ViewBag.Error = "Something went wrong while logging in.";
                return View();
            }
        }

        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    ViewBag.Error = "Username and password are required.";
                    return View();
                }

                username = username.Trim();

                if (_db.Users.Any(x => x.Username == username))
                {
                    ViewBag.Error = "Username already exists.";
                    return View();
                }

                var user = new User
                {
                    Username = username,
                    PasswordHash = PasswordHelper.Hash(password),
                    Role = "User"
                };

                _db.Users.Add(user);
                _db.SaveChanges();

                return RedirectToAction("Login");
            }
            catch (Exception)
            {
                ViewBag.Error = "Error while creating user.";
                return View();
            }
        }

        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string username)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username))
                {
                    ViewBag.Message = "Username is required.";
                    return View();
                }

                var user = _db.Users.FirstOrDefault(x => x.Username == username.Trim());
                if (user != null)
                {
                    user.ResetToken = PasswordHelper.GenerateToken();
                    user.ResetTokenExpiry = DateTime.Now.AddMinutes(15);
                    _db.SaveChanges();
                    ViewBag.Token = user.ResetToken; // demo only
                }

                ViewBag.Message = "If user exists, reset token generated.";
                return View();
            }
            catch (Exception)
            {
                ViewBag.Message = "Something went wrong.";
                return View();
            }
        }

        [AllowAnonymous]
        public ActionResult ResetPassword(string token)
        {
            try
            {
                var user = _db.Users.FirstOrDefault(x =>
                    x.ResetToken == token && x.ResetTokenExpiry > DateTime.Now);

                if (user == null)
                    return RedirectToAction("Login");

                ViewBag.Token = token;
                return View();
            }
            catch (Exception)
            {
                return RedirectToAction("Login");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(string token, string newPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    ViewBag.Error = "Password is required.";
                    ViewBag.Token = token;
                    return View();
                }

                var user = _db.Users.FirstOrDefault(x =>
                    x.ResetToken == token && x.ResetTokenExpiry > DateTime.Now);

                if (user == null)
                    return RedirectToAction("Login");

                user.PasswordHash = PasswordHelper.Hash(newPassword);
                user.ResetToken = null;
                user.ResetTokenExpiry = null;
                _db.SaveChanges();

                return RedirectToAction("Login");
            }
            catch (Exception)
            {
                ViewBag.Error = "Failed to reset password.";
                ViewBag.Token = token;
                return View();
            }
        }

        [Authorize]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
    }
}
