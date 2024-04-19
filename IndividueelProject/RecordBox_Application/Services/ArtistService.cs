using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Services
{
    public class ArtistService
    {
        private readonly IArtistDal _artistDal;

        public ArtistService(IArtistDal artistDal)
        {
            _artistDal = artistDal;
        }

        public List<Artist> GetAll()
        {
            List<ArtistDto> artistsDTOs = _artistDal.GetAll();

            List<Artist> artists = new List<Artist>();
            foreach (ArtistDto artistDTO in artistsDTOs)
            {
                artists.Add(ArtistMapper.ToDomain(artistDTO));
            }

            return artists;
        }

        public List<Artist> GetByRelease(Guid releaseId, bool? isMainArtist)
        {
            List<Artist> artists = new List<Artist>();

            List<ArtistDto> artistsDTOs = _artistDal.GetByRelease(releaseId, isMainArtist);

            foreach (ArtistDto artistDTO in artistsDTOs)
            {
                artists.Add(ArtistMapper.ToDomain(artistDTO));
            }

            return artists;
        }

        public Artist? GetById(Guid id)
        {
            ArtistDto? artistDTO = _artistDal.GetById(id);
            Artist? artist = null;

            if (artistDTO != null)
            {
                artist = ArtistMapper.ToDomain(artistDTO);
            }

            return artist;
        }

        public void Create(Artist artist)
        {
            ArtistDto artistDTO = ArtistMapper.ToArtistDTO(artist);
            _artistDal.Create(artistDTO);
        }

        public void Update(Artist artist)
        {
            ArtistDto artistDTO = ArtistMapper.ToArtistDTO(artist);
            _artistDal.Update(artistDTO);
        }

        public void Delete(Artist artist)
        {
            if (artist.CanBeDeleted())
            {
                _artistDal.Delete(artist.ArtistId);
            } else
            {
                throw new InvalidOperationException("Artist cannot be deleted");
            }
        }
    }
}
