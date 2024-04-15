namespace RecordBox_WebApp.ViewModels.ReleaseVariantImage
{
    public record ReleaseVariantImageVM
    {
        public required Guid RvImageId { get; init; }
        public required Guid ReleaseVariantId { get; init; }
        public required string Name { get; init; }
        public required bool IsThumbnail { get; init; }
    }
}
