namespace RecordBox_Application.DataTransferObjects.ReleaseArtist
{
    public record ReleaseArtistCreationDto
    {
        public required Guid ReleaseId { get; init; }
        public required Guid ArtistId { get; init; }
        public required bool IsMainArtist { get; init; }
    }
}
