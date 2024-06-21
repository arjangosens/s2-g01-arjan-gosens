using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.ViewModels.Artist
{
    public record ArtistOverviewVM
    {
        public List<ArtistItemVM> Artists { get; init; } = [];
        public LoggedInUserVM? LoggedInUser { get; init; }
        public ArtistFilterVM? Filter { get; init; }
    }
}
