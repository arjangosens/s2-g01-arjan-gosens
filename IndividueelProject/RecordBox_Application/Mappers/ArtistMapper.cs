using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Mappers
{
    public static class ArtistMapper
    {
        public static Artist ToDomain(ArtistDTO artistDTO)
        {
            return new Artist(artistDTO.ArtistId, artistDTO.Name, artistDTO.Description, artistDTO.ImageUrl);
        }

        public static ArtistDTO ToArtistDTO(Artist artist)
        {
            return new ArtistDTO(artist.ArtistId, artist.Name, artist.Description, artist.ImageUrl);
        }
    }
}
