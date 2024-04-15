using System.ComponentModel.DataAnnotations;

namespace RecordBox_WebApp.ViewModels.ReleaseVariantImage
{
    public record ModifyReleaseVariantImageVM
    {
        public string? Title { get; init; }
        public Guid? RvImageId { get; init; }
        public required Guid ReleaseVariantId { get; init; }

        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; init; }

        public bool IsThumbnail { get; init; } = false;

        [Required(ErrorMessage = "Image data is required")]
        public IFormFile? ImageData { get; init; }
    }
}
