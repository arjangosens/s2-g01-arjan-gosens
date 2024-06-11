using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.ViewModels.Release
{
    public record ReleaseFilterVM
    {
        public string? Name { get; init; }
        public ReleaseType? ReleaseType { get; init; }
        public string? Genre { get; init; }
        public Guid? ArtistId { get; init; }
        public ReleaseSortField SortField { get; init; } = ReleaseSortField.Name;
        public bool SortOrderAsc { get; init; } = true;
    }
}
