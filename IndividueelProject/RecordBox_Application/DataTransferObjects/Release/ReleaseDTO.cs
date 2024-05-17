using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public record ReleaseDto
    {
        public required Guid ReleaseId { get; init; }
        public required string Name { get; init; }
        public required ReleaseType ReleaseType { get; init; }
        public string? ImageUrl { get; init; }
        public string? Genre { get; init; }
        public DateOnly? ReleaseDate { get; init; }
        public List<string> Songs { get; init; } = [];
        public List<ArtistDto> MainArtists { get; init; } = [];
        public List<ArtistDto> FeaturedArtists { get; init; } = [];
    }
}
