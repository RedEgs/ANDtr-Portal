using Microsoft.AspNetCore.Identity;

namespace ANDtr.Models;

// One row per account - employees AND customers (their role says which).
// IdentityUser already has Id, UserName, Email, PasswordHash, etc.
public class AppUser : IdentityUser
{
    public string? DisplayName { get; set; }

    // What to show on screen: the display name if they have one, otherwise their username
    public string ShownName => string.IsNullOrWhiteSpace(DisplayName) ? UserName ?? "" : DisplayName;
}
