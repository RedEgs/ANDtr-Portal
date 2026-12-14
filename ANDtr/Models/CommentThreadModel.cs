namespace ANDtr.Models;

// What the shared comment thread (Views/Shared/_CommentThread.cshtml) needs.
// Used on both the employee's review page and the customer's shared review page.
public record CommentThreadModel(ReviewNotice Link, HashSet<string> CustomerIds, string CurrentUserId);
