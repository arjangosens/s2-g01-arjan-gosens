namespace RecordBox_WebApp.ViewModels.Artist
{
    public record ArtistItemVM
    {
        public required Guid ArtistId { get; init; }
        public required string Name { get; init; }
        public string? ImageUrl { get; init; }
    }
}
