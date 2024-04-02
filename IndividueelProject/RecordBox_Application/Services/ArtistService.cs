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
        private IArtistDal _artistDal;

        public ArtistService(IArtistDal artistDal)
        {
            _artistDal = artistDal;
        }

        public List<Artist> GetAll()
        {
            List<ArtistDTO> artistsDTOs = new List<ArtistDTO>();

            artistsDTOs = _artistDal.GetAll();

            List<Artist> artists = new List<Artist>();
            foreach (ArtistDTO artistDTO in artistsDTOs)
            {
                artists.Add(ArtistMapper.ToDomain(artistDTO));
            }

            return artists;
        }

        public List<Artist> GetByRelease(Guid releaseId, bool? isMainArtist)
        {
            List<Artist> artists = new List<Artist>();

            List<ArtistDTO> artistsDTOs = _artistDal.GetByRelease(releaseId, isMainArtist);

            foreach (ArtistDTO artistDTO in artistsDTOs)
            {
                artists.Add(ArtistMapper.ToDomain(artistDTO));
            }

            return artists;
        }

        public Artist? GetById(Guid id)
        {
            ArtistDTO? artistDTO = _artistDal.GetById(id);
            Artist? artist = null;

            if (artistDTO != null)
            {
                artist = ArtistMapper.ToDomain(artistDTO);
            }

            return artist;
        }

        public void Create(Artist artist)
        {
            ArtistDTO artistDTO = ArtistMapper.ToArtistDTO(artist);
            _artistDal.Create(artistDTO);
        }

        public void Update(Artist artist)
        {
            ArtistDTO artistDTO = ArtistMapper.ToArtistDTO(artist);
            _artistDal.Update(artistDTO);
        }

        public void Delete(Artist artist)
        {
            if (artist.CanBeDeleted())
            {
                _artistDal.Delete(artist.ArtistId);
            } else
            {
                throw new Exception("Artist cannot be deleted");
            }
        }
    }
}
