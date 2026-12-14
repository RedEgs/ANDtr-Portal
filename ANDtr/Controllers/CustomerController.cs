using ANDtr.Data;
using ANDtr.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ANDtr.Controllers;

// The customer's side of the portal: reviews an employee has shared with them.
// A customer only ever sees reviews shared with THEM - every lookup goes through SharedWithMe.
[Authorize(Roles = Roles.Customer)]
public class CustomerController : Controller
{
    private readonly DatabaseContext _db;
    private readonly UserManager<AppUser> _userManager;

    public CustomerController(DatabaseContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Id of the logged-in customer ([Authorize] means there always is one)
    private string CurrentUserId => _userManager.GetUserId(User)!;

    // Reviews that have been shared with the logged-in customer (and not un-shared since)
    private IQueryable<RiskReview> SharedWithMe =>
        _db.RiskReviews.Where(r => r.Shares.Any(s => s.CustomerId == CurrentUserId));

    // GET /Customer  ->  "Shared with me": every review shared with this customer, newest share first
    public async Task<IActionResult> Index()
    {
        var userId = CurrentUserId;
        var reviews = await _db.ReviewShares.AsNoTracking()
            .Where(s => s.CustomerId == userId)
            .OrderByDescending(s => s.SharedAt)
            .Select(s => new SharedReviewSummary(
                s.RiskReview!.Id,
                s.RiskReview.Title,
                s.RiskReview.Description,
                s.RiskReview.CreatedBy!.DisplayName ?? s.RiskReview.CreatedBy.UserName ?? "",
                s.RiskReview.Notices.Count,
                s.SharedAt))
            .ToListAsync();
        return View(reviews);
    }

    // GET /Customer/Details/5  ->  a shared review: its notices and the comments on them (read-only apart from commenting)
    public async Task<IActionResult> Details(int id)
    {
        var model = await LoadSharedReview(id);
        return model == null ? NotFound() : View(model);
    }

    // GET /Customer/Report/5  ->  the shared review as a printable report (Views/Shared/Report.cshtml)
    public async Task<IActionResult> Report(int id)
    {
        var model = await LoadSharedReview(id);
        return model == null ? NotFound() : View(model);
    }

    // Everything the shared review page shows. Returns null if the review doesn't exist
    // or isn't shared with this customer - the same answer either way, so ids can't be probed.
    private async Task<ReviewDetailsViewModel?> LoadSharedReview(int id)
    {
        var review = await SharedWithMe.AsNoTracking()
            .Where(r => r.Id == id)
            .Include(r => r.CreatedBy)
            .Include(r => r.Notices.OrderByDescending(n => n.AddedAt)).ThenInclude(n => n.Product)
            .Include(r => r.Notices).ThenInclude(n => n.Comments.OrderBy(c => c.CreatedAt)).ThenInclude(c => c.Author)
            .AsSplitQuery()   // one query per list instead of one huge joined result
            .FirstOrDefaultAsync();

        if (review == null)
        {
            return null;
        }

        // A review can be shared with several customers (possibly different companies), so each
        // customer sees ANDtr's comments and their own - never another customer's.
        var customerIds = (await _userManager.GetUsersInRoleAsync(Roles.Customer)).Select(c => c.Id).ToHashSet();
        foreach (var link in review.Notices)
        {
            link.Comments = link.Comments
                .Where(c => c.AuthorId == CurrentUserId || !customerIds.Contains(c.AuthorId))
                .ToList();
        }

        return new ReviewDetailsViewModel
        {
            Review = review,
            CustomerIds = customerIds,
            CurrentUserId = CurrentUserId,
        };
    }

    // POST /Customer/AddComment  (the comment box under a notice on a shared review)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int reviewNoticeId, string? text)
    {
        var userId = CurrentUserId;
        var link = await _db.ReviewNotices
            .FirstOrDefaultAsync(n => n.Id == reviewNoticeId
                                      && n.RiskReview!.Shares.Any(s => s.CustomerId == userId));
        if (link == null)
        {
            return NotFound();   // not a notice in a review shared with this customer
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
                AuthorId = userId,
                Text = text,
                CreatedAt = DateTime.UtcNow,
            });
            await _db.SaveChangesAsync();
        }

        // #notice-12 scrolls the page back to the notice they were commenting on
        return Redirect(Url.Action(nameof(Details), new { id = link.RiskReviewId }) + $"#notice-{reviewNoticeId}");
    }

    // POST /Customer/DeleteComment/7  (customers can delete their own comments, while the review is still shared)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userId = CurrentUserId;
        var comment = await _db.Comments
            .Include(c => c.ReviewNotice)
            .FirstOrDefaultAsync(c => c.Id == id && c.AuthorId == userId
                                      && c.ReviewNotice!.RiskReview!.Shares.Any(s => s.CustomerId == userId));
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

// One row of the "Shared with me" list
public record SharedReviewSummary(int Id, string Title, string Description, string SharedBy, int NoticeCount, DateTime SharedAt);
