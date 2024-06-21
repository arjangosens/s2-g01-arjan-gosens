using RecordBox_Domain.Enums;

namespace RecordBox_Application.DataTransferObjects.User
{
    public record UpdateUserDto
    {
        public required Guid UserId { get; init; }
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
        public string? Email { get; init; }
        public string? Password { get; init; }
        public Role? Role { get; init; }
    }
}
