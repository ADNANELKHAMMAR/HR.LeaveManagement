using System.ComponentModel.DataAnnotations;

namespace HR.LeaveManagement.BlazorUI.Models
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Enter your email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choose a password.")]
        [MinLength(6, ErrorMessage = "Use at least 6 characters, with upper and lower case letters, a number and a symbol.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your first name.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your last name.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Choose a username.")]
        [MinLength(6, ErrorMessage = "Use at least 6 characters.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Repeat your password.")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;  // for verification only
    }
}
