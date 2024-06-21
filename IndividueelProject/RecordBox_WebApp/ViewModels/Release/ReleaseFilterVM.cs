using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.ViewModels.Release
{
    public class ReleaseFilterVM
    {
        public string? Name { get; set; }
        public ReleaseType? ReleaseType { get; set; }
        public string? Genre { get; set; }
        public Guid? ArtistId { get; set; }
        public ReleaseSortField SortField { get; set; } = ReleaseSortField.Name;
        public bool SortOrderAsc { get; set; } = true;
        public PaginationVM Pagination { get; set; } = new PaginationVM();
    }
}
