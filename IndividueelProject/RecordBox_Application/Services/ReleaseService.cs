using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Common;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseArtist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.MapperExtensions;
using RecordBox_Application.Utilities;
using RecordBox_Application.Validators;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

namespace RecordBox_Application.Services
{
    public class ReleaseService
    {
        private readonly IReleaseDal _releaseDal;
        private readonly IArtistDal _artistDal;
        private readonly ReleaseValidator _releaseValidator;

        public ReleaseService(IReleaseDal releaseDal, IArtistDal artistDal)
        {
            _releaseDal = releaseDal;
            _artistDal = artistDal;
            _releaseValidator = new ReleaseValidator();
        }

        public DataResult<List<Release>> GetAll(string? name = null, ReleaseType? releaseType = null, string? genre = null, Guid? artistId = null, ReleaseSortField sortField = ReleaseSortField.Name, bool sortOrderAsc = true, int pageNumber = 1, int itemsPerPage = 20)
        {
            DataResult<List<Release>> result;
            ReleaseFilterDto filterDto = new()
            {
                Name = name,
                ReleaseType = releaseType,
                Genre = genre,
                ArtistId = artistId,
                SortField = sortField,
                SortOrderAsc = sortOrderAsc
            };

            PaginationDto paginationDto = new()
            {
                PageNumber = pageNumber,
                ItemsPerPage = itemsPerPage
            };

            List<Release> releases = [];
            DataResult<List<ReleaseCollectionItemDto>> getAllReleasesResult = _releaseDal.GetAll(filterDto, paginationDto);

            if (getAllReleasesResult.IsSuccessWithData())
            {
                foreach (ReleaseCollectionItemDto releaseDTO in getAllReleasesResult.Data!)
                {
                    releases.Add(releaseDTO.ToDomain());
                }

                result = ValidationUtils.ValidateReleases(releases).ToDataResult(releases)!;
            }
            else
            {
                result = DataResult<List<Release>>.FailureResult(getAllReleasesResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        public DataResult<Pagination> GetAllPaginationInfo(string? name = null, ReleaseType? releaseType = null, string? genre = null, Guid? artistId = null, ReleaseSortField sortField = ReleaseSortField.Name, bool sortOrderAsc = true, int itemsPerPage = 20)
        {
            DataResult<Pagination> result;
            ReleaseFilterDto filterDto = new()
            {
                Name = name,
                ReleaseType = releaseType,
                Genre = genre,
                ArtistId = artistId,
                SortField = sortField,
                SortOrderAsc = sortOrderAsc
            };

            DataResult<int> getAllCount = _releaseDal.GetAllCount(filterDto);

            if (getAllCount.IsSuccessWithData())
            {
                Pagination pagination = new(getAllCount.Data!, itemsPerPage);
                result = DataResult<Pagination>.SuccessResult(pagination);
            }
            else
            {
                result = DataResult<Pagination>.FailureResult(getAllCount.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        public DataResult<List<Release>> GetByArtist(Guid artistId, bool? isMainArtist)
        {
            DataResult<List<Release>> result;
            DataResult<List<ReleaseCollectionItemDto>> getByArtistResult = _releaseDal.GetByArtist(artistId, isMainArtist);

            if (getByArtistResult.IsSuccessWithData())
            {
                List<Release> releases = [];
                foreach (ReleaseCollectionItemDto releaseDTO in getByArtistResult.Data!)
                {
                    releases.Add(releaseDTO.ToDomain());
                }

                result = ValidationUtils.ValidateReleases(releases).ToDataResult(releases)!;
            }
            else
            {
                result = DataResult<List<Release>>.FailureResult(getByArtistResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        public DataResult<Release?> GetById(Guid id)
        {
            DataResult<Release?> result;
            DataResult<ReleaseDto?> getByIdResult = _releaseDal.GetById(id);

            if (getByIdResult.IsSuccessWithData())
            {
                Release release = getByIdResult.Data!.ToDomain();
                result = _releaseValidator.Validate(release).ToDataResult(release);
            }
            else
            {
                result = DataResult<Release?>.FailureResult(getByIdResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        public Result Create(Release release, Guid artistId)
        {
            Result result = _releaseValidator.Validate(release).ToResult();
            if (result.Success)
            {
                ReleaseCreationDto dto = release.ToReleaseCreationDTO(artistId);
                result = _releaseDal.Create(dto);
            }

            return result;
        }

        public Result Update(Release release)
        {
            Result result = _releaseValidator.Validate(release).ToResult();
            if (result.Success)
            {
                ReleaseDto dto = release.ToReleaseDTO();
                result = _releaseDal.Update(dto);
            }

            return result;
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
            Result result = release.RemoveArtist(artist);
            if (result.Success)
            {
                result = _releaseValidator.Validate(release).ToResult();

                if (result.Success)
                {
                    result = _releaseDal.RemoveArtist(release.ReleaseId, artist.ArtistId);
                }
            }

            return result;
        }
    }
}
