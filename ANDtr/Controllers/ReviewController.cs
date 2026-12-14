using ANDtr.Data;
using ANDtr.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ANDtr.Controllers;

// The "My Reviews" tab: an employee's risk reviews and the notices saved in them.
// Employees only see and change their OWN reviews - every action goes through FindMyReview.
[Authorize(Roles = Roles.Employee)]
public class ReviewController : Controller
{
    private readonly DatabaseContext _db;
    private readonly UserManager<AppUser> _userManager;

    public ReviewController(DatabaseContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Id of the logged-in employee ([Authorize] means there always is one)
    private string CurrentUserId => _userManager.GetUserId(User)!;

    // The review with this id, but only if the logged-in employee created it (otherwise null)
    private Task<RiskReview?> FindMyReview(int id)
    {
        return _db.RiskReviews.FirstOrDefaultAsync(r => r.Id == id && r.CreatedById == CurrentUserId);
    }

    // GET /Review  ->  list of my reviews, newest first
    public async Task<IActionResult> Index()
    {
        var reviews = await _db.RiskReviews.AsNoTracking()
            .Where(r => r.CreatedById == CurrentUserId)
            .Include(r => r.Notices)
            .Include(r => r.Shares)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return View(reviews);
    }

    // GET /Review/Details/5  ->  one review with its notices
    public async Task<IActionResult> Details(int id)
    {
        var review = await _db.RiskReviews.AsNoTracking()
            .Where(r => r.Id == id && r.CreatedById == CurrentUserId)
            .Include(r => r.Notices.OrderByDescending(n => n.AddedAt)).ThenInclude(n => n.Product)
            .FirstOrDefaultAsync();

        if (review == null)
        {
            return NotFound();   // doesn't exist, or belongs to another employee - same answer either way
        }
        return View(review);
    }

    // GET /Review/Create
    public IActionResult Create()
    {
        return View(new ReviewForm());
    }

    // POST /Review/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewForm form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var review = new RiskReview
        {
            Title = form.Title.Trim(),
            Description = form.Description?.Trim() ?? "",
            CreatedAt = DateTime.UtcNow,
            CreatedById = CurrentUserId,
        };
        _db.RiskReviews.Add(review);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Created \"{review.Title}\". Add notices to it from the Search tab.";
        return RedirectToAction(nameof(Details), new { id = review.Id });
    }

    // GET /Review/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var review = await FindMyReview(id);
        if (review == null)
        {
            return NotFound();
        }

        ViewData["ReviewId"] = id;
        return View(new ReviewForm { Title = review.Title, Description = review.Description });
    }

    // POST /Review/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReviewForm form)
    {
        var review = await FindMyReview(id);
        if (review == null)
        {
            return NotFound();
        }
        if (!ModelState.IsValid)
        {
            ViewData["ReviewId"] = id;
            return View(form);
        }

        review.Title = form.Title.Trim();
        review.Description = form.Description?.Trim() ?? "";
        await _db.SaveChangesAsync();

        TempData["Message"] = "Review updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Review/Delete/5  (removes its notice links, comments and shares too - see DatabaseContext)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await FindMyReview(id);
        if (review == null)
        {
            return NotFound();
        }

        _db.RiskReviews.Remove(review);
        await _db.SaveChangesAsync();

        TempData["Message"] = $"Deleted \"{review.Title}\".";
        return RedirectToAction(nameof(Index));
    }
}
