using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.ViewModels.User
{
    public record UserFilterVM
    {
        public string? Name { get; init; }
        public string? Email { get; init; }
        public Role? Role { get; init; }
    }
}
