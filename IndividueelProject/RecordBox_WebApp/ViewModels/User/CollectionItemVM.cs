using RecordBox_Domain.Enums;

namespace RecordBox_WebApp.ViewModels.User
{
    public record CollectionItemVM
    {
        public required string ReleaseName { get; init; }
        public required Guid ReleaseVariantId { get; init; }
        public required ReleaseFormat Format { get; init; }
        public required DateOnly ReleaseDate { get; init; }
        public required string Location { get; init; }
        public Guid? ThumbnailId { get; init; }
    }
}
