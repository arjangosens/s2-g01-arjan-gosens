using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.ViewModels.User
{
    public record LoggedInUserVM
    {
        public required Guid UserId { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string Email { get; init; }
        public required Role Role { get; init; }
    }
}
