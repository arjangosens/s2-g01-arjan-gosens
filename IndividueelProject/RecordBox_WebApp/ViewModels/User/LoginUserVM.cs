using System.ComponentModel.DataAnnotations;

namespace RecordBox_WebApp.ViewModels.User
{
    public record LoginUserVM
    {
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; init; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; init; } = string.Empty;
        public string? ReturnUrl { get; init; }
    }
}
