using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.ViewModels.User
{
    public record LoggedInUserVM
    {
        public Guid UserId { get; init; }
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public string Email { get; init; }
        public Role Role { get; init; }
    }
}
