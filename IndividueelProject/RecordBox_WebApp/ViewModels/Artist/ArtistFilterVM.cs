using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.ViewModels.Artist
{
    public record ArtistFilterVM
    {
        public string? Name { get; init; }
        public ArtistSortField SortField { get; init; } = ArtistSortField.Name;
        public bool SortOrderAsc { get; init; } = true;
    }
}
