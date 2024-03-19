using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public class ReleaseDTO
    {
        public Guid ReleaseId { get; private set; }
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; }
        public string? ImageUrl { get; set; }
        public string? Genre { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public List<string> Songs { get; set; }
        public List<ArtistDTO> MainArtists { get; set; }
        public List<ArtistDTO> FeaturedArtists { get; set; }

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
