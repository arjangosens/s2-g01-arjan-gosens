using RecordBox_Domain.Enums;

namespace RecordBox_Application.DataTransferObjects.User
{
    public record UserFilterDto
    {
        public string? Name { get; init; }
        public string? Email { get; init; }
        public Role? Role { get; init; }
    }
}
