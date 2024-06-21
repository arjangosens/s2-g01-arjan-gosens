using RecordBox_WebApp.ViewModels.Artist;
using System.ComponentModel.DataAnnotations;

namespace RecordBox_WebApp.ViewModels.Release
{
    public record ReleaseArtistVM
    {
        public List<ArtistItemVM> AvailableArtists { get; init; } = [];
        public List<ArtistItemVM> ExistingArtists { get; init; } = [];
        public Guid ReleaseId { get; init; }
        public string? ReleaseName { get; init; }
        [Required(ErrorMessage = "Please select an artist.")]
        public Guid? ArtistId { get; init; }
        public bool IsMainArtist { get; init; }
    }
}
