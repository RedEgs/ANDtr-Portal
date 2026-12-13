using Microsoft.AspNetCore.Identity;

namespace ANDtr.Models;

// One row per account - employees AND customers (their role says which).
// IdentityUser already has Id, UserName, Email, PasswordHash, etc.
public class AppUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
