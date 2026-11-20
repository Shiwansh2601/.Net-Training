using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApp.Models.ViewModels
{
    /// <summary>
    /// ViewModel specifically designed for capturing user credentials during Login.
    /// ViewModels decouple the database entity from the UI layer.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; } = false;

        // Stores optional URL to return to after successful login (e.g., if redirected by [Authorize])
        public string? ReturnUrl { get; set; }
    }
}
