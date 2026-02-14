using System;
using System.Linq;
using System.Web.Mvc;
using CrudOperation.Data;
using CrudOperation.Helpers;
using CrudOperation.Models;

namespace CrudOperation.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly AppDbContext _db = new AppDbContext();

        public ActionResult Index()
        {
            try
            {
                var users = _db.Users.OrderBy(x => x.Username).ToList();
                return View(users);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new User[0]);
            }
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string username, string password)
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
                    PasswordHash = PasswordHelper.Hash(password)
                };

                _db.Users.Add(user);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        public ActionResult Edit(int? id)
        {
            try
            {
                if (id == null) return RedirectToAction("Index");

                var user = _db.Users.Find(id.Value);
                if (user == null) return HttpNotFound();

                return View(user);
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, string username, string newPassword)
        {
            try
            {
                var user = _db.Users.Find(id);
                if (user == null) return RedirectToAction("Index");

                if (string.IsNullOrWhiteSpace(username))
                {
                    ViewBag.Error = "Username is required.";
                    return View(user);
                }

                user.Username = username.Trim();

                if (!string.IsNullOrWhiteSpace(newPassword))
                {
                    user.PasswordHash = PasswordHelper.Hash(newPassword);
                }

                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        public ActionResult Delete(int? id)
        {
            try
            {
                if (id == null) return RedirectToAction("Index");

                var user = _db.Users.Find(id.Value);
                if (user == null) return HttpNotFound();

                return View(user);
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var user = _db.Users.Find(id);
                if (user != null)
                {
                    _db.Users.Remove(user);
                    _db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }
    }
}
