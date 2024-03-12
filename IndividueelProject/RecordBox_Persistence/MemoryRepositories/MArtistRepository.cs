using RecordBox_Application.DataTransferObjects;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Persistence.MemoryRepositories
{
    public class MArtistRepository : IArtistRepository
    {
        private List<Artist> _artists;

        public MArtistRepository()
        {
            _artists = new List<Artist>()
            {
                new Artist(Guid.NewGuid(), "The Beatles", "The Beatles is a band...", "https://upload.wikimedia.org/wikipedia/commons/thumb/6/61/The_Beatles_arrive_at_JFK_Airport.jpg/1280px-The_Beatles_arrive_at_JFK_Airport.jpg"),
                new Artist(Guid.NewGuid(), "The Rolling Stones", null, "https://upload.wikimedia.org/wikipedia/commons/a/af/Stones_members_montage2.jpg"),
                new Artist(Guid.NewGuid(), "The Who", null, null)
            };
        }

        public void Create(ArtistDTO artist)
        {
            _artists.Add(new Artist(artist.ArtistId, artist.Name, artist.Description, artist.ImageUrl));
        }

        public void Delete(Guid id)
        {
            _artists.RemoveAll(a => a.ArtistId == id);
        }

        public List<ArtistDTO> GetAll()
        {
            return _artists.Select(a => ArtistMapper.ToArtistDTO(a)).ToList();
        }

        public ArtistDTO? GetById(Guid id)
        {
            return _artists.Where(a => a.ArtistId == id).Select(a => ArtistMapper.ToArtistDTO(a)).FirstOrDefault();
        }

        public void Update(ArtistDTO artist)
        {
            Artist? artistToUpdate = _artists.FirstOrDefault(a => a.ArtistId == artist.ArtistId);

            if (artistToUpdate != null)
            {
                artistToUpdate.Name = artist.Name;
                artistToUpdate.Description = artist.Description;
                artistToUpdate.ImageUrl = artist.ImageUrl;
            }
        }
    }
}
