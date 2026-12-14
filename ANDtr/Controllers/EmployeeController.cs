using ANDtr.Data;
using ANDtr.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
    private readonly UserManager<AppUser> _userManager;

    public EmployeeController(DatabaseContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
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
                    EF.Functions.Like(p.ProductCodeName, pattern) ||
                    EF.Functions.Like(p.ProductDescription, pattern) ||
                    EF.Functions.Like(p.FirmName, pattern) ||
                    EF.Functions.Like(p.ManufacturerRecallReason, pattern) ||
                    EF.Functions.Like(p.RecallNumber, pattern));
            }
        }

        if (!string.IsNullOrEmpty(recallClass))
        {
            query = query.Where(p => p.RecallClass == recallClass);
        }

        if (!string.IsNullOrEmpty(productCode))
        {
            query = query.Where(p => p.ProductCode == productCode);
        }

        // Count first, then let the database sort (newest first) and fetch only the page we need.
        // Notices with no posted date go last; Id keeps the order stable between pages.
        var totalCount = query.Count();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var model = new EmployeeSearchViewModel
        {
            Query = q,
            RecallClass = recallClass,
            ProductCode = productCode,
            TotalCount = totalCount,
            Page = page,
            TotalPages = totalPages,
            Results = query
                .OrderBy(p => p.InternetPostedDate == null)
                .ThenByDescending(p => p.InternetPostedDate)
                .ThenBy(p => p.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList(),
            Selected = selected == null ? null : _db.Products.AsNoTracking().FirstOrDefault(p => p.Id == selected),
            ProductCodes = _db.Products.Select(p => p.ProductCode).Distinct().OrderBy(c => c).ToList(),
        };

        // For the right-hand panel: which of my reviews could this notice go in, and which already have it
        if (model.Selected != null)
        {
            var userId = _userManager.GetUserId(User);
            var selectedId = model.Selected.Id;
            model.MyReviews = _db.RiskReviews.AsNoTracking()
                .Where(r => r.CreatedById == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewOption(r.Id, r.Title, r.Notices.Any(n => n.ProductId == selectedId)))
                .ToList();
        }

        return View(model);
    }
}
