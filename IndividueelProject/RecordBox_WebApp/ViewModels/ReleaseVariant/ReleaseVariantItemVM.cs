using RecordBox_Domain;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.Release;

namespace RecordBox_WebApp.ViewModels.ReleaseVariant
{
    public record ReleaseVariantItemVM
    {
        public required Guid ReleaseVariantId { get; init; }
        public required ReleaseFormat Format { get; init; }
        public required DateOnly ReleaseDate { get; init; }
        public required string Location { get; init; }
        public Guid? ThumbnailId { get; init; }
        public bool IsInUserCollection { get; init; } = false;
    }
}
