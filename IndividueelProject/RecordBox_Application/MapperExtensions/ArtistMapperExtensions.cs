using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.MapperExtensions
{
    public static class ArtistMapperExtensions
    {
        public static Artist ToDomain(this ArtistDto artistDTO)
        {
            return new Artist(artistDTO.ArtistId, artistDTO.Name, artistDTO.Description, artistDTO.ImageUrl);
        }

        public static ArtistDto ToArtistDTO(this Artist artist)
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
