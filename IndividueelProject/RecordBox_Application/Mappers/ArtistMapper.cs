using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Mappers
{
    public static class ArtistMapper
    {
        public static Artist ToDomain(ArtistDto artistDTO)
        {
            return new Artist(artistDTO.ArtistId, artistDTO.Name, artistDTO.Description, artistDTO.ImageUrl);
        }

        public static ArtistDto ToArtistDTO(Artist artist)
        {
            return new ArtistDto()
            {
                ArtistId = artist.ArtistId,
                Name = artist.Name,
                Description = artist.Description,
                ImageUrl = artist.ImageUrl
            };
        }
    }
}
