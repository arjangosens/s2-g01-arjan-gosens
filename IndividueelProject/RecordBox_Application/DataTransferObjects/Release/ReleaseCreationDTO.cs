using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public class ReleaseCreationDTO
    {
        public Guid ReleaseId { get; private set; }
        public Guid ArtistId { get; set; }
        public string Name { get; set; }
        public ReleaseType ReleaseType { get; set; }
        public DateOnly? ReleaseDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? Genre { get; set; }
        public List<string> Songs { get; set; }
        
        public ReleaseCreationDTO(Guid releaseId, Guid artistId, string name, ReleaseType releaseType)
        {
            Songs = new List<string>();
            ReleaseId = releaseId;
            ArtistId = artistId;
            Name = name;
            ReleaseType = releaseType;
        }

        public ReleaseCreationDTO(Guid releaseId, Guid artistId, string name, ReleaseType releaseType, string? imageUrl, string? genre, List<string> songs)
        {
            ReleaseId = releaseId;
            ArtistId = artistId;
            Name = name;
            ReleaseType = releaseType;
            ImageUrl = imageUrl;
            Genre = genre;
            Songs = songs;
        }
    }
}
