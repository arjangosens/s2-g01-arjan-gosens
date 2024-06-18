using RecordBox_Domain.Enums;

namespace RecordBox_Application.DataTransferObjects.User
{
    public record UserCollectionItemDto
    {
        public required Guid UserId { get; init; }
        public required string Email { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required Role Role { get; init; }
    }
}
