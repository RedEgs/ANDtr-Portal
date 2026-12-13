using ANDtr.Data;
using ANDtr.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ANDtr.Controllers;

// Only logged-in employees can use anything in here.
// Anyone else is sent to /Login (set up in Program.cs).
[Authorize(Roles = Roles.Employee)]
public class EmployeeController : Controller
{
    private const int PageSize = 20;
    private readonly DatabaseContext _db;

    public EmployeeController(DatabaseContext db)
    {
        _db = db;
    }

    // GET /Employee?q=pump&recallClass=1&productCode=BSZ&page=2&selected=15
    public IActionResult Index(string? q, string? recallClass, string? productCode, int page = 1, int? selected = null)
    {
        q = q?.Trim();
        productCode = productCode?.Trim().ToUpperInvariant();

        IQueryable<Product> query = _db.Products.AsNoTracking();

        // Keyword search: every word must appear somewhere in the notice
        // (so "pump battery" finds notices mentioning both, in any field)
        if (!string.IsNullOrEmpty(q))
        {
            foreach (var word in q.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var pattern = $"%{word}%";
                query = query.Where(p =>
                    EF.Functions.Like(p.TradeName, pattern) ||
                    EF.Functions.Like(p.CodeName, pattern) ||
                    EF.Functions.Like(p.FirmName, pattern) ||
                    EF.Functions.Like(p.RecallReason, pattern) ||
                    EF.Functions.Like(p.RecallNum, pattern));
            }
        }

        if (!string.IsNullOrEmpty(recallClass))
        {
            query = query.Where(p => p.RecallClass == recallClass);
        }

        if (!string.IsNullOrEmpty(productCode))
        {
            query = query.Where(p => p.Name == productCode);   // the PRODUCT CODE column is stored in Name
        }

        // Dates are stored as "MM/DD/YYYY" text, which the database can't sort properly,
        // so sort newest-first here in C#. Fine for a dataset this size (~600 rows).
        var matches = query.ToList()
            .OrderByDescending(p => p.PostedDate() ?? DateTime.MinValue)
            .ToList();

        var totalPages = Math.Max(1, (int)Math.Ceiling(matches.Count / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var model = new EmployeeSearchViewModel
        {
            Query = q,
            RecallClass = recallClass,
            ProductCode = productCode,
            TotalCount = matches.Count,
            Page = page,
            TotalPages = totalPages,
            Results = matches.Skip((page - 1) * PageSize).Take(PageSize).ToList(),
            Selected = selected == null ? null : _db.Products.AsNoTracking().FirstOrDefault(p => p.Id == selected),
            ProductCodes = _db.Products.Select(p => p.Name).Distinct().OrderBy(c => c).ToList(),
        };

        return View(model);
    }
}
