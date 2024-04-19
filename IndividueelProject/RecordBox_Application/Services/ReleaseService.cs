using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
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
    public class ReleaseService
    {
        private readonly IReleaseDal _releaseDal;

        public ReleaseService(IReleaseDal releaseDal)
        {
            _releaseDal = releaseDal;
        }

        public List<Release> GetAll()
        {
            List<Release> releases = new List<Release>();

            List<ReleaseCollectiontemDto> releasesDTOs = _releaseDal.GetAll();

            foreach (ReleaseCollectiontemDto releaseDTO in releasesDTOs)
            {
                releases.Add(ReleaseMapper.ToDomain(releaseDTO));
            }

            return releases;
        }

        public List<Release> GetByArtist(Guid artistId, bool? isMainArtist)
        {
            List<Release> releases = new List<Release>();

            List<ReleaseCollectiontemDto> releasesDTOs = _releaseDal.GetByArtist(artistId, isMainArtist);

            foreach (ReleaseCollectiontemDto releaseDTO in releasesDTOs)
            {
                releases.Add(ReleaseMapper.ToDomain(releaseDTO));
            }

            return releases;
        }

        public Release? GetById(Guid id)
        {
            Release? release = null;
            ReleaseDto? releaseDTO = _releaseDal.GetById(id);

            if (releaseDTO != null)
            {
                release = ReleaseMapper.ToDomain(releaseDTO);
            }

            return release;
        }

        public void Create(Release release, Guid artistId)
        {
            ReleaseCreationDto dto = ReleaseMapper.ToReleaseCreationDTO(release, artistId);

            _releaseDal.Create(dto);
        }

        public void Update(Release release)
        {
            ReleaseDto dto = ReleaseMapper.ToReleaseDTO(release);

            _releaseDal.Update(dto);
        }

        public void Delete(Guid id)
        {
            _releaseDal.Delete(id);
        }

        public void AddArtist(Guid releaseId, Guid artistId, bool isMainArtist)
        {
            ReleaseArtistCreationDto releaseArtistCreationDTO = new ReleaseArtistCreationDto() { 
                ReleaseId = releaseId,
                ArtistId = artistId,
                IsMainArtist = isMainArtist
            };

            _releaseDal.AddArtist(releaseArtistCreationDTO);
        }

        public void RemoveArtist(Release release, Artist artist)
        {
            if (release.RemoveArtist(artist)) {
                _releaseDal.RemoveArtist(release.ReleaseId, artist.ArtistId);
            }
        }
    }
}
