using System;
using System.Linq;
using System.Web.Mvc;
using CrudOperation.Data;
using CrudOperation.Models;

namespace CrudOperation.Controllers
{
    [Authorize]
    public class EntriesController : Controller
    {
        private readonly AppDbContext _db = new AppDbContext();

        // Helper to extract real DB error
        private string GetDbError(Exception ex)
        {
            if (ex == null) return "Unknown error";

            if (ex.InnerException != null && ex.InnerException.InnerException != null)
                return ex.InnerException.InnerException.Message;

            if (ex.InnerException != null)
                return ex.InnerException.Message;

            return ex.Message;
        }

        // GET: /Entries
        public ActionResult Index()
        {
            try
            {
                var list = _db.Entries.OrderByDescending(x => x.CreatedAt).ToList();
                return View(list);
            }
            catch (Exception ex)
            {
                ViewBag.Error = GetDbError(ex);
                return View(Enumerable.Empty<Entry>());
            }
        }

        // GET: /Entries/Create
        public ActionResult Create()
        {
            return View(new Entry());
        }

        // POST: /Entries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Entry model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                model.CreatedAt = DateTime.Now;
                _db.Entries.Add(model);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = GetDbError(ex);
                return View(model);
            }
        }

        // GET: /Entries/Edit/5
        public ActionResult Edit(int? id)
        {
            try
            {
                if (!id.HasValue)
                    return RedirectToAction("Index");

                var entry = _db.Entries.Find(id.Value);
                if (entry == null)
                    return HttpNotFound();

                return View(entry);
            }
            catch (Exception ex)
            {
                TempData["Error"] = GetDbError(ex);
                return RedirectToAction("Index");
            }
        }

        // POST: /Entries/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Entry model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var dbEntry = _db.Entries.FirstOrDefault(x => x.Id == model.Id);
                if (dbEntry == null)
                    return HttpNotFound();

                // Capture old values
                var oldDebit = dbEntry.Debit;
                var oldCredit = dbEntry.Credit;

                // Update fields
                dbEntry.Account = model.Account;
                dbEntry.Narration = model.Narration;
                dbEntry.Currency = model.Currency;
                dbEntry.Credit = model.Credit;
                dbEntry.Debit = model.Debit;

                // Audit per field (matches your table design)
                if (oldDebit != model.Debit)
                {
                    _db.AuditLogs.Add(new AuditLog
                    {
                        TableName = "Entries",
                        FieldName = "Debit",
                        OldValue = oldDebit?.ToString(),
                        NewValue = model.Debit?.ToString(),
                        ChangedAt = DateTime.Now,
                        ChangedBy = 1 // TODO: replace with logged-in user id
                    });
                }

                if (oldCredit != model.Credit)
                {
                    _db.AuditLogs.Add(new AuditLog
                    {
                        TableName = "Entries",
                        FieldName = "Credit",
                        OldValue = oldCredit?.ToString(),
                        NewValue = model.Credit?.ToString(),
                        ChangedAt = DateTime.Now,
                        ChangedBy = 1
                    });
                }

                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = GetDbError(ex);
                return View(model);
            }
        }

        // GET: /Entries/Delete/5
        public ActionResult Delete(int? id)
        {
            try
            {
                if (!id.HasValue)
                    return RedirectToAction("Index");

                var entry = _db.Entries.Find(id.Value);
                if (entry == null)
                    return HttpNotFound();

                return View(entry);
            }
            catch (Exception ex)
            {
                TempData["Error"] = GetDbError(ex);
                return RedirectToAction("Index");
            }
        }

        // POST: /Entries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var entry = _db.Entries.Find(id);
                if (entry == null)
                    return RedirectToAction("Index");

                // Audit delete
                _db.AuditLogs.Add(new AuditLog
                {
                    TableName = "Entries",
                    FieldName = "Delete",
                    OldValue = entry.Id.ToString(),
                    NewValue = "Deleted",
                    ChangedAt = DateTime.Now,
                    ChangedBy = 1
                });

                _db.Entries.Remove(entry);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = GetDbError(ex);
                return RedirectToAction("Index");
            }
        }
    }
}
