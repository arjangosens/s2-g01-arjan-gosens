using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.Interfaces;
using RecordBox_Application.MapperExtensions;
using RecordBox_Application.Utilities;
using RecordBox_Application.Validators;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;

namespace RecordBox_Application.Services
{
    public class ArtistService
    {
        private readonly IArtistDal _artistDal;
        private readonly ArtistValidator _artistValidator;

        public ArtistService(IArtistDal artistDal)
        {
            _artistDal = artistDal;
            _artistValidator = new ArtistValidator();
        }

        public DataResult<List<Artist>> GetAll(string? name = null, ArtistSortField sortField = ArtistSortField.Name, bool sortOrderAsc = true)
        {
            DataResult<List<Artist>> result;

            ArtistFilterDto filterDto = new()
            {
                Name = name,
                SortField = sortField,
                SortOrderAsc = sortOrderAsc
            };

            DataResult<List<ArtistDto>> getAllResult = _artistDal.GetAll(filterDto);

            if (getAllResult.Success)
            {
                List<Artist> artists = [];
                foreach (ArtistDto artistDTO in getAllResult.Data!)
                {
                    artists.Add(artistDTO.ToDomain());
                }

                result = ValidationUtils.ValidateArtists(artists).ToDataResult(artists)!;
            }
            else
            {
                result = DataResult<List<Artist>>.FailureResult(getAllResult.ErrorMessage!);
            }
            return result;
        }

        public DataResult<List<Artist>> GetByRelease(Guid releaseId, bool? isMainArtist)
        {
            DataResult<List<Artist>> result;
            DataResult<List<ArtistDto>> getByReleaseResult = _artistDal.GetByRelease(releaseId, isMainArtist);

            if (getByReleaseResult.Success)
            {
                List<Artist> artists = [];
                List<ArtistDto> artistsDTOs = getByReleaseResult.Data!;

                foreach (ArtistDto artistDTO in artistsDTOs)
                {
                    artists.Add(artistDTO.ToDomain());
                }

                result = ValidationUtils.ValidateArtists(artists).ToDataResult(artists)!;
            }
            else
            {
                result = DataResult<List<Artist>>.FailureResult(getByReleaseResult.ErrorMessage!);
            }

            return result;
        }

        public DataResult<Artist?> GetById(Guid id)
        {
            DataResult<Artist?> result;
            DataResult<ArtistDto?> getByIdResult = _artistDal.GetById(id);

            if (getByIdResult.Success)
            {
                Artist? artist = getByIdResult.Data!.ToDomain();
                result = _artistValidator.Validate(artist).ToDataResult(artist);
            }
            else
            {
                result = DataResult<Artist?>.FailureResult(getByIdResult.ErrorMessage!);
            }

            return result;
        }

        public Result Create(Artist artist)
        {
            Result result = _artistValidator.Validate(artist).ToResult();
            if (result.Success)
            {
                ArtistDto artistDTO = artist.ToArtistDTO();
                result = _artistDal.Create(artistDTO);
            }

            return result;
        }

        public Result Update(Artist artist)
        {
            Result result = _artistValidator.Validate(artist).ToResult();
            if (result.Success)
            {
                ArtistDto artistDTO = artist.ToArtistDTO();
                result = _artistDal.Update(artistDTO);
            }

            return result;
        }

        public Result Delete(Artist artist)
        {
            Result result = _artistValidator.Validate(artist).ToResult();
            if (result.Success)
            {
                if (artist.CanBeDeleted())
                {
                    result = _artistDal.Delete(artist.ArtistId);
                }
                else
                {
                    result = Result.FailureResult("Artist cannot be deleted");
                }
            }

            return result;
        }
    }
}
