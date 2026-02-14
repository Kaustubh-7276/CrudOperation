using System;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using CrudOperation.Data;
using CrudOperation.Models;

namespace CrudOperation.Controllers
{
    [Authorize]
    public class AuditController : Controller
    {
        private readonly AppDbContext _db = new AppDbContext();

        private string GetDbError(Exception ex)
        {
            if (ex == null) return "Unknown error";

            if (ex.InnerException != null && ex.InnerException.InnerException != null)
                return ex.InnerException.InnerException.Message;

            if (ex.InnerException != null)
                return ex.InnerException.Message;

            return ex.Message;
        }

        // GET: /Audit
        public ActionResult Index(string tableName, string fieldName, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var query = _db.AuditLogs.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tableName))
                {
                    query = query.Where(x => x.TableName == tableName);
                }

                if (!string.IsNullOrWhiteSpace(fieldName))
                {
                    query = query.Where(x => x.FieldName.Contains(fieldName));
                }

                if (fromDate.HasValue)
                {
                    query = query.Where(x => x.ChangedAt >= fromDate.Value);
                }

                if (toDate.HasValue)
                {
                    var end = toDate.Value.Date.AddDays(1); // include full day
                    query = query.Where(x => x.ChangedAt < end);
                }

                var logs = query
                    .OrderByDescending(x => x.ChangedAt)
                    .Take(500)
                    .ToList();

                // For dropdown
                ViewBag.Tables = _db.AuditLogs
                                    .Select(x => x.TableName)
                                    .Distinct()
                                    .OrderBy(x => x)
                                    .ToList();

                // Keep filters in view
                ViewBag.SelectedTable = tableName;
                ViewBag.FieldName = fieldName;
                ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
                ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

                return View(logs);
            }
            catch (Exception ex)
            {
                ViewBag.Error = GetDbError(ex);
                return View(Enumerable.Empty<AuditLog>());
            }
        }

        // GET: /Audit/ExportCsv
        public ActionResult ExportCsv(string tableName, string fieldName, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var query = _db.AuditLogs.AsQueryable();

                if (!string.IsNullOrWhiteSpace(tableName))
                    query = query.Where(x => x.TableName == tableName);

                if (!string.IsNullOrWhiteSpace(fieldName))
                    query = query.Where(x => x.FieldName.Contains(fieldName));

                if (fromDate.HasValue)
                    query = query.Where(x => x.ChangedAt >= fromDate.Value);

                if (toDate.HasValue)
                {
                    var end = toDate.Value.Date.AddDays(1);
                    query = query.Where(x => x.ChangedAt < end);
                }

                var data = query.OrderByDescending(x => x.ChangedAt).ToList();

                var sb = new StringBuilder();
                sb.AppendLine("TableName,FieldName,OldValue,NewValue,ChangedAt,ChangedBy");

                foreach (var row in data)
                {
                    sb.AppendLine($"\"{row.TableName}\",\"{row.FieldName}\",\"{row.OldValue}\",\"{row.NewValue}\",\"{row.ChangedAt}\",\"{row.ChangedBy}\"");
                }

                var bytes = Encoding.UTF8.GetBytes(sb.ToString());
                return File(bytes, "text/csv", "AuditLogs.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = GetDbError(ex);
                return RedirectToAction("Index");
            }
        }
    }
}
