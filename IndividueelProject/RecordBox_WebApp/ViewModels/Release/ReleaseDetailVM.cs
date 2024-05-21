using RecordBox_WebApp.ViewModels.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecordBox_WebApp.ViewModels.ReleaseVariant;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.User;

namespace RecordBox_WebApp.ViewModels.Release
{
    public record ReleaseDetailVM
    {
        public required Guid ReleaseId { get; init; }
        public required string Name { get; init; }
        public required ReleaseType ReleaseType { get; init; }
        public DateOnly? ReleaseDate { get; init; }
        public string? ImageUrl { get; init; }
        public string? Genre { get; init; }
        public List<string> Songs { get; init; } = [];
        public List<ArtistItemVM> MainArtists { get; init; } = [];
        public List<ArtistItemVM> FeaturedArtists { get; init; } = [];

        public List<ReleaseVariantItemVM> Variants { get; init; } = [];
        public LoggedInUserVM? LoggedInUser { get; init; }
    }
}
