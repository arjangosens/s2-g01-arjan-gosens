using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects
{
    public class ArtistDTO
    {
        public Guid ArtistId { get; private set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }

        public ArtistDTO(Guid artistId, string name, string? description, string? imageUrl)
        {
            ArtistId = artistId;
            Name = name;
            Description = description;
            ImageUrl = imageUrl;
        }

        public ArtistDTO(Artist artist)
        {
            ArtistId = artist.ArtistId;
            Name = artist.Name;
            Description = artist.Description;
            ImageUrl = artist.ImageUrl;
        }
    }
}
