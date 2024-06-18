using RecordBox_Domain.Enums;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public record ReleaseFilterDto
    {
        public string? Name { get; init; }
        public ReleaseType? ReleaseType { get; init; }
        public string? Genre { get; init; }
        public Guid? ArtistId { get; init; }
        public ReleaseSortField SortField { get; init; } = ReleaseSortField.Name;
        public bool SortOrderAsc { get; init; } = true;
    }
}
