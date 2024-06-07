using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Domain;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.Release;
using RecordBox_WebApp.ViewModels.ReleaseVariantImage;
using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.ViewModels.ReleaseVariant
{
    public record ReleaseVariantDetailVM
    {
        public required Guid ReleaseVariantId { get; init; }
        public required ReleaseItemVM Release { get; init; }
        public required ReleaseFormat Format { get; init; }
        public required DateOnly ReleaseDate { get; init; }
        public required string Location { get; init; }
        public string? Barcode { get; init; }
        public string? Notes { get; init; }
        public string? Color { get; init; }
        public int? Rpm { get; init; }
        public bool? Is180Gram { get; init; }
        public Guid? ThumbnailId { get; init; }
        public List<ReleaseVariantImageVM> Images { get; init; } = [];
        public bool? IsInUserCollection { get; init; }
        public LoggedInUserVM? LoggedInUser { get; init; }
    }
}
