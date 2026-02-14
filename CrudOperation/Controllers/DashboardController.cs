using System;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using CrudOperation.Data;

namespace CrudOperation.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db = new AppDbContext();

        // GET: /Dashboard
        public ActionResult Index(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var query = _db.Entries.AsQueryable();

                if (fromDate.HasValue)
                    query = query.Where(x => x.CreatedAt >= fromDate.Value);

                if (toDate.HasValue)
                {
                    var end = toDate.Value.Date.AddDays(1);
                    query = query.Where(x => x.CreatedAt < end);
                }

                // 1) Account-wise
                var byAccount = query
                    .GroupBy(x => x.Account)
                    .Select(g => new {
                        Account = g.Key,
                        Credit = g.Sum(x => (decimal?)x.Credit) ?? 0m,
                        Debit = g.Sum(x => (decimal?)x.Debit) ?? 0m
                    })
                    .OrderBy(x => x.Account)
                    .ToList();

                // 2) Monthly (materialize then format)
                var monthlyRaw = query
                    .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                    .Select(g => new {
                        g.Key.Year,
                        g.Key.Month,
                        Credit = g.Sum(x => (decimal?)x.Credit) ?? 0m,
                        Debit = g.Sum(x => (decimal?)x.Debit) ?? 0m
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToList();

                var monthly = monthlyRaw.Select(x => new {
                    Label = x.Year + "-" + x.Month.ToString("D2"),
                    Credit = x.Credit,
                    Debit = x.Debit
                }).ToList();

                // 3) Ratio
                var totalCredit = query.Sum(x => (decimal?)x.Credit) ?? 0m;
                var totalDebit = query.Sum(x => (decimal?)x.Debit) ?? 0m;

                ViewBag.AccountLabels = byAccount.Select(x => x.Account).ToArray();
                ViewBag.AccountCredits = byAccount.Select(x => x.Credit).ToArray();
                ViewBag.AccountDebits = byAccount.Select(x => x.Debit).ToArray();

                ViewBag.MonthLabels = monthly.Select(x => x.Label).ToArray();
                ViewBag.MonthCredits = monthly.Select(x => x.Credit).ToArray();
                ViewBag.MonthDebits = monthly.Select(x => x.Debit).ToArray();

                ViewBag.TotalCredit = totalCredit;
                ViewBag.TotalDebit = totalDebit;

                ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
                ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.AccountLabels = new string[0];
                ViewBag.AccountCredits = new decimal[0];
                ViewBag.AccountDebits = new decimal[0];
                ViewBag.MonthLabels = new string[0];
                ViewBag.MonthCredits = new decimal[0];
                ViewBag.MonthDebits = new decimal[0];
                ViewBag.TotalCredit = 0m;
                ViewBag.TotalDebit = 0m;
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: /Dashboard/Data (for auto-refresh)
        [HttpGet]
        public JsonResult Data(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var query = _db.Entries.AsQueryable();

                if (fromDate.HasValue)
                    query = query.Where(x => x.CreatedAt >= fromDate.Value);

                if (toDate.HasValue)
                {
                    var end = toDate.Value.Date.AddDays(1);
                    query = query.Where(x => x.CreatedAt < end);
                }

                var byAccount = query
                    .GroupBy(x => x.Account)
                    .Select(g => new {
                        Account = g.Key,
                        Credit = g.Sum(x => (decimal?)x.Credit) ?? 0m,
                        Debit = g.Sum(x => (decimal?)x.Debit) ?? 0m
                    })
                    .OrderBy(x => x.Account)
                    .ToList();

                var monthlyRaw = query
                    .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                    .Select(g => new {
                        g.Key.Year,
                        g.Key.Month,
                        Credit = g.Sum(x => (decimal?)x.Credit) ?? 0m,
                        Debit = g.Sum(x => (decimal?)x.Debit) ?? 0m
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToList();

                var monthly = monthlyRaw.Select(x => new {
                    Label = x.Year + "-" + x.Month.ToString("D2"),
                    Credit = x.Credit,
                    Debit = x.Debit
                }).ToList();

                var totalCredit = query.Sum(x => (decimal?)x.Credit) ?? 0m;
                var totalDebit = query.Sum(x => (decimal?)x.Debit) ?? 0m;

                return Json(new
                {
                    accountLabels = byAccount.Select(x => x.Account).ToArray(),
                    accountCredits = byAccount.Select(x => x.Credit).ToArray(),
                    accountDebits = byAccount.Select(x => x.Debit).ToArray(),
                    monthLabels = monthly.Select(x => x.Label).ToArray(),
                    monthCredits = monthly.Select(x => x.Credit).ToArray(),
                    monthDebits = monthly.Select(x => x.Debit).ToArray(),
                    totalCredit,
                    totalDebit
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: /Dashboard/ExportCsv
        public ActionResult ExportCsv(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var query = _db.Entries.AsQueryable();

                if (fromDate.HasValue)
                    query = query.Where(x => x.CreatedAt >= fromDate.Value);

                if (toDate.HasValue)
                {
                    var end = toDate.Value.Date.AddDays(1);
                    query = query.Where(x => x.CreatedAt < end);
                }

                var byAccount = query
                    .GroupBy(x => x.Account)
                    .Select(g => new {
                        Account = g.Key,
                        Credit = g.Sum(x => (decimal?)x.Credit) ?? 0m,
                        Debit = g.Sum(x => (decimal?)x.Debit) ?? 0m
                    })
                    .OrderBy(x => x.Account)
                    .ToList();

                var monthlyRaw = query
                    .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
                    .Select(g => new {
                        g.Key.Year,
                        g.Key.Month,
                        Credit = g.Sum(x => (decimal?)x.Credit) ?? 0m,
                        Debit = g.Sum(x => (decimal?)x.Debit) ?? 0m
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToList();

                var monthly = monthlyRaw.Select(x => new {
                    Label = x.Year + "-" + x.Month.ToString("D2"),
                    Credit = x.Credit,
                    Debit = x.Debit
                }).ToList();

                var totalCredit = query.Sum(x => (decimal?)x.Credit) ?? 0m;
                var totalDebit = query.Sum(x => (decimal?)x.Debit) ?? 0m;

                var sb = new StringBuilder();
                sb.AppendLine("=== Account-wise Summary ===");
                sb.AppendLine("Account,Credit,Debit");
                foreach (var a in byAccount)
                    sb.AppendLine($"\"{a.Account}\",{a.Credit},{a.Debit}");

                sb.AppendLine();
                sb.AppendLine("=== Monthly Trend ===");
                sb.AppendLine("Month,Credit,Debit");
                foreach (var m in monthly)
                    sb.AppendLine($"{m.Label},{m.Credit},{m.Debit}");

                sb.AppendLine();
                sb.AppendLine("=== Overall Ratio ===");
                sb.AppendLine("Type,Amount");
                sb.AppendLine($"Credit,{totalCredit}");
                sb.AppendLine($"Debit,{totalDebit}");

                return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "Dashboard_Report.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
