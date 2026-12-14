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

    // GET /Review/Details/5  ->  one review with its notices and their comments
    public async Task<IActionResult> Details(int id)
    {
        var review = await _db.RiskReviews.AsNoTracking()
            .Where(r => r.Id == id && r.CreatedById == CurrentUserId)
            .Include(r => r.Notices.OrderByDescending(n => n.AddedAt)).ThenInclude(n => n.Product)
            .Include(r => r.Notices).ThenInclude(n => n.Comments.OrderBy(c => c.CreatedAt)).ThenInclude(c => c.Author)
            .AsSplitQuery()   // one query per list instead of one huge joined result
            .FirstOrDefaultAsync();

        if (review == null)
        {
            return NotFound();   // doesn't exist, or belongs to another employee - same answer either way
        }

        var customers = await _userManager.GetUsersInRoleAsync(Roles.Customer);
        return View(new ReviewDetailsViewModel
        {
            Review = review,
            CustomerIds = customers.Select(c => c.Id).ToHashSet(),
            CurrentUserId = CurrentUserId,
        });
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

    // POST /Review/AddNotice  (the "Add to review" button next to a notice on the Search tab)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNotice(int reviewId, int productId, string? returnUrl = null)
    {
        var review = await FindMyReview(reviewId);
        if (review == null || !await _db.Products.AnyAsync(p => p.Id == productId))
        {
            return NotFound();
        }

        if (await _db.ReviewNotices.AnyAsync(n => n.RiskReviewId == reviewId && n.ProductId == productId))
        {
            TempData["Error"] = $"That notice is already in \"{review.Title}\".";
        }
        else
        {
            _db.ReviewNotices.Add(new ReviewNotice
            {
                RiskReviewId = reviewId,
                ProductId = productId,
                AddedAt = DateTime.UtcNow,
            });
            try
            {
                await _db.SaveChangesAsync();
                TempData["Message"] = $"Added to \"{review.Title}\".";
            }
            catch (DbUpdateException)
            {
                // The unique (review, notice) index caught a double-click that slipped past the check above
                TempData["Error"] = $"That notice is already in \"{review.Title}\".";
            }
        }

        // Back to the search page they came from (keeping their search), or to the review
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }
        return RedirectToAction(nameof(Details), new { id = reviewId });
    }

    // POST /Review/RemoveNotice/12  (12 = the ReviewNotice link, not the notice itself; its comments go too)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveNotice(int id)
    {
        var link = await _db.ReviewNotices
            .Include(n => n.RiskReview)
            .FirstOrDefaultAsync(n => n.Id == id && n.RiskReview!.CreatedById == CurrentUserId);
        if (link == null)
        {
            return NotFound();
        }

        _db.ReviewNotices.Remove(link);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Notice removed from the review.";
        return RedirectToAction(nameof(Details), new { id = link.RiskReviewId });
    }

    // POST /Review/AddComment  (the comment box under a notice on the review page)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int reviewNoticeId, string? text)
    {
        var link = await _db.ReviewNotices
            .Include(n => n.RiskReview)
            .FirstOrDefaultAsync(n => n.Id == reviewNoticeId && n.RiskReview!.CreatedById == CurrentUserId);
        if (link == null)
        {
            return NotFound();
        }

        text = text?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            TempData["Error"] = "Write something before posting a comment.";
        }
        else if (text.Length > Comment.MaxLength)
        {
            TempData["Error"] = $"Comments can be up to {Comment.MaxLength} characters.";
        }
        else
        {
            _db.Comments.Add(new Comment
            {
                ReviewNoticeId = reviewNoticeId,
                AuthorId = CurrentUserId,
                Text = text,
                CreatedAt = DateTime.UtcNow,
            });
            await _db.SaveChangesAsync();
        }

        // #notice-12 scrolls the page back to the notice they were commenting on
        return Redirect(Url.Action(nameof(Details), new { id = link.RiskReviewId }) + $"#notice-{reviewNoticeId}");
    }

    // POST /Review/DeleteComment/7  (employees can delete their own comments, not customers')
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var comment = await _db.Comments
            .Include(c => c.ReviewNotice!).ThenInclude(n => n.RiskReview)
            .FirstOrDefaultAsync(c => c.Id == id && c.AuthorId == CurrentUserId
                                      && c.ReviewNotice!.RiskReview!.CreatedById == CurrentUserId);
        if (comment == null)
        {
            return NotFound();
        }

        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Comment deleted.";
        var link = comment.ReviewNotice!;
        return Redirect(Url.Action(nameof(Details), new { id = link.RiskReviewId }) + $"#notice-{link.Id}");
    }
}
