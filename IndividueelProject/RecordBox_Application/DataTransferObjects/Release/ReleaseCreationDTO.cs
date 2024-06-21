using RecordBox_Domain.Enums;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public record ReleaseCreationDto
    {
        public required Guid ReleaseId { get; init; }
        public required Guid ArtistId { get; init; }
        public required string Name { get; init; }
        public required ReleaseType ReleaseType { get; init; }
        public DateOnly? ReleaseDate { get; init; }
        public string? ImageUrl { get; init; }
        public string? Genre { get; init; }
        public string? Songs { get; init; }
    }
}
