namespace RecordBox_WebApp.ViewModels.Release
{
    public record ReleaseIndexVM
    {
        public required List<ReleaseItemVM> Releases { get; init; }
    }
}
