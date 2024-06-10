using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.Artist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_WebApp.ViewModels.Release
{
    public record ReleaseItemVM
    {
        public required Guid ReleaseId { get; init; }
        public required string Name { get; init; }
        public required ReleaseType ReleaseType { get; init; }
        public string? ImageUrl { get; init; }
        public string? Genre { get; init; }
        public DateOnly? ReleaseDate { get; init; }
        public List<ArtistItemVM> MainArtists { get; init; } = [];
    }
}
