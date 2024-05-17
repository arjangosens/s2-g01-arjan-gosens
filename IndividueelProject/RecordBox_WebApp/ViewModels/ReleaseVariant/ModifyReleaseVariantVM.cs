using RecordBox_Domain;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.Release;
using RecordBox_WebApp.ViewModels.ReleaseVariantImage;
using System.ComponentModel.DataAnnotations;

namespace RecordBox_WebApp.ViewModels.ReleaseVariant
{
    public record ModifyReleaseVariantVM
    {
        public string? Title { get; init; }

        public string? ReleaseName { get; init; }

        public Guid? ReleaseId { get; init; }

        public Guid? ReleaseVariantId { get; init; }

        [Required(ErrorMessage = "Format is required")]
        public ReleaseFormat? Format { get; init; }

        [Required(ErrorMessage = "Release date is required")]
        public DateOnly? ReleaseDate { get; init; }

        [Required(ErrorMessage = "Location is required")]
        public string? Location { get; init; }

        public string? Barcode { get; init; }
        public string? Notes { get; init; }
        public string? Color { get; init; }
        public int? Rpm { get; init; }
        public bool Is180Gram { get; init; } = false;
        public List<ReleaseVariantImageVM> Images { get; init; } = [];
    }
}
