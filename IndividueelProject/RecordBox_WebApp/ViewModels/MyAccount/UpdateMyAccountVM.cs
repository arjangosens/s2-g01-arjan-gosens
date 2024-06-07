using System.ComponentModel.DataAnnotations;

namespace RecordBox_WebApp.ViewModels.MyAccount
{
    public record UpdateMyAccountVM
    {
        [Required(ErrorMessage = "Current password is required")]
        public string? CurrentPassword { get; init; }

        [Required(ErrorMessage = "First name is required")]
        public string? FirstName { get; init; }

        [Required(ErrorMessage = "Last name is required")]
        public string? LastName { get; init; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; init; }

        public string? NewPassword { get; init; }

        [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        public string? ConfirmNewPassword { get; init; }
    }
}
