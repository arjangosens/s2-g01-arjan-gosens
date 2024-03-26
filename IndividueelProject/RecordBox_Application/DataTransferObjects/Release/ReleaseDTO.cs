using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public record ReleaseDTO
    {
        public Guid ReleaseId { get; init; }
        public string Name { get; init; }
        public ReleaseType ReleaseType { get; init; }
        public string? ImageUrl { get; init; }
        public string? Genre { get; init; }
        public DateOnly? ReleaseDate { get; init; }
        public List<string> Songs { get; init; }
        public List<ArtistDTO> MainArtists { get; init; }
        public List<ArtistDTO> FeaturedArtists { get; init; }

        public ReleaseDTO(Guid releaseId, string name, ReleaseType releaseType)
        {
            Songs = new List<string>();
            MainArtists = new List<ArtistDTO>();
            FeaturedArtists = new List<ArtistDTO>();

            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
        }

        public ReleaseDTO(Guid releaseId, string name, ReleaseType releaseType, string? imageUrl, string? genre, List<string> songs)
        {
            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
            ImageUrl = imageUrl;
            Genre = genre;
            Songs = songs;
            MainArtists = new List<ArtistDTO>();
            FeaturedArtists = new List<ArtistDTO>();
        }

        public ReleaseDTO(Guid releaseId, string name, ReleaseType releaseType, string? imageUrl, string? genre, List<string> songs, List<ArtistDTO> mainArtists, List<ArtistDTO> featuredArtists)
        {
            ReleaseId = releaseId;
            Name = name;
            ReleaseType = releaseType;
            ImageUrl = imageUrl;
            Genre = genre;
            Songs = songs;
            MainArtists = mainArtists;
            FeaturedArtists = featuredArtists;
        }
    }
}
