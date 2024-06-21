using RecordBox_WebApp.ViewModels.Artist;

namespace RecordBox_WebApp.ViewModels.Release
{
    public record ReleaseIndexVM
    {
        public required List<ReleaseItemVM> Releases { get; init; }
        public ReleaseFilterVM? Filter { get; init; }

        public List<ArtistItemVM> Artists { get; init; } = [];
    }
}
