using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.Mappers;
using RecordBox_Domain.Entities;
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
        private readonly IArtistDal _artistDal;

        public ReleaseService(IReleaseDal releaseDal, IArtistDal artistDal)
        {
            _releaseDal = releaseDal;
            _artistDal = artistDal;
        }

        public DataResult<List<Release>> GetAll()
        {
            DataResult<List<Release>> result;
            List<Release> releases = [];
            DataResult<List<ReleaseCollectionItemDto>> getAllReleasesResult = _releaseDal.GetAll();

            if (getAllReleasesResult.Success && getAllReleasesResult.Data != null)
            {
                foreach (ReleaseCollectionItemDto releaseDTO in getAllReleasesResult.Data)
                {
                    releases.Add(ReleaseMapper.ToDomain(releaseDTO));
                }

                result = DataResult<List<Release>>.SuccessResult(releases);
            }
            else
            {
                result = DataResult<List<Release>>.FailureResult(getAllReleasesResult.ErrorMessage ?? "Something went wrong");
            }

            return result;
        }

        public DataResult<List<Release>> GetByArtist(Guid artistId, bool? isMainArtist)
        {
            DataResult<List<Release>> result;
            DataResult<List<ReleaseCollectionItemDto>> getByArtistResult = _releaseDal.GetByArtist(artistId, isMainArtist);

            if (getByArtistResult.Success && getByArtistResult.Data != null)
            {
                List<Release> releases = [];
                foreach (ReleaseCollectionItemDto releaseDTO in getByArtistResult.Data)
                {
                    releases.Add(ReleaseMapper.ToDomain(releaseDTO));
                }

                result = DataResult<List<Release>>.SuccessResult(releases);
            }
            else
            {
                result = DataResult<List<Release>>.FailureResult(getByArtistResult.ErrorMessage ?? "Something went wrong");
            }

            return result;
        }

        public DataResult<Release?> GetById(Guid id)
        {
            DataResult<Release?> result;
            DataResult<ReleaseDto?> getByIdResult = _releaseDal.GetById(id);

            if (getByIdResult.Success && getByIdResult.Data != null)
            {
                Release release = ReleaseMapper.ToDomain(getByIdResult.Data);
                result = DataResult<Release?>.SuccessResult(release);
            }
            else
            {
                result = DataResult<Release?>.FailureResult(getByIdResult.ErrorMessage ?? "Something went wrong");
            }

            return result;
        }

        public Result Create(Release release, Guid artistId)
        {
            ReleaseCreationDto dto = ReleaseMapper.ToReleaseCreationDTO(release, artistId);
            return _releaseDal.Create(dto);
        }

        public Result Update(Release release)
        {
            ReleaseDto dto = ReleaseMapper.ToReleaseDTO(release);
            return _releaseDal.Update(dto);
        }

        public Result Delete(Guid id)
        {
            return _releaseDal.Delete(id);
        }

        public Result AddArtist(Guid releaseId, Guid artistId, bool isMainArtist)
        {
            Result result;
            DataResult<List<ArtistDto>> getArtistsByReleaseResult = _artistDal.GetByRelease(releaseId, null);
            List<ArtistDto> artists = getArtistsByReleaseResult.Data ?? [];

            if (artists.Exists(a => a.ArtistId == artistId))
            {
                result = Result.FailureResult("Artist is already added to release");
            }
            else
            {
                ReleaseArtistCreationDto releaseArtistCreationDTO = new()
                {
                    ReleaseId = releaseId,
                    ArtistId = artistId,
                    IsMainArtist = isMainArtist
                };

                result = _releaseDal.AddArtist(releaseArtistCreationDTO);
            }

            return result;
        }

        public Result RemoveArtist(Release release, Artist artist)
        {
            Result result;
            Result removeArtistResult = release.RemoveArtist(artist);
            if (removeArtistResult.Success)
            {
                result = _releaseDal.RemoveArtist(release.ReleaseId, artist.ArtistId);
            }
            else
            {
                result = removeArtistResult;
            }

            return result;
        }
    }
}
