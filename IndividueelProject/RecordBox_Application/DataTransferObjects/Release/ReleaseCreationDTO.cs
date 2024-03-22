using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public record ReleaseCreationDTO
    {
        public Guid ReleaseId { get; init; }
        public Guid ArtistId { get; init; }
        public string Name { get; init; }
        public ReleaseType ReleaseType { get; init; }
        public DateOnly? ReleaseDate { get; init; }
        public string? ImageUrl { get; init; }
        public string? Genre { get; init; }
        public List<string> Songs { get; init; }
        
        public ReleaseCreationDTO(Guid releaseId, Guid artistId, string name, ReleaseType releaseType)
        {
            Songs = new List<string>();
            ReleaseId = releaseId;
            ArtistId = artistId;
            Name = name;
            ReleaseType = releaseType;
        }

        public ReleaseCreationDTO(Guid releaseId, Guid artistId, string name, ReleaseType releaseType, DateOnly? releaseDate, string? imageUrl, string? genre, List<string> songs)
        {
            ReleaseId = releaseId;
            ArtistId = artistId;
            Name = name;
            ReleaseType = releaseType;
            ReleaseDate = releaseDate;
            ImageUrl = imageUrl;
            Genre = genre;
            Songs = songs;
        }
    }
}
