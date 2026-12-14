namespace ANDtr.Models;

// A comment on a notice in a review. Written by an employee or a customer -
// both are AppUsers, so one AuthorId covers both (their role says which).
public class Comment
{
    public const int MaxLength = 2000;

    public int Id { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public int ReviewNoticeId { get; set; }
    public ReviewNotice? ReviewNotice { get; set; }

    public string AuthorId { get; set; } = "";
    public AppUser? Author { get; set; }
}
