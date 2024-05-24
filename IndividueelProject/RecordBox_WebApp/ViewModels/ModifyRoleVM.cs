using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.User;
using System.ComponentModel.DataAnnotations;

namespace RecordBox_WebApp.ViewModels
{
    public record ModifyRoleVM
    {
        [Required]
        public Role? SelectedRole { get; init; }

        public UserItemVM? User { get; init; }
        public string? returnUrl { get; init; }
    }
}
