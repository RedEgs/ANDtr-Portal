using System.ComponentModel.DataAnnotations;

namespace ANDtr.Models;

// What the Login and Sign Up forms post back. Shared because both have the same two boxes.
public class AuthForm
{
    [Required(ErrorMessage = "Enter your email or username.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
