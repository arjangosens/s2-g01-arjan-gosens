using RecordBox_Application.DataTransferObjects.Artist;
using RecordBox_Application.DataTransferObjects.Release;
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
    public class ArtistService
    {
        private readonly IArtistDal _artistDal;

        public ArtistService(IArtistDal artistDal)
        {
            _artistDal = artistDal;
        }

        public DataResult<List<Artist>> GetAll()
        {
            DataResult<List<Artist>> result;
            DataResult<List<ArtistDto>> getAllResult = _artistDal.GetAll();

            if (getAllResult.Success)
            {
                List<Artist> artists = [];
                foreach (ArtistDto artistDTO in getAllResult.Data!)
                {
                    artists.Add(ArtistMapper.ToDomain(artistDTO));
                }

                result = DataResult<List<Artist>>.SuccessResult(artists);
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
                    artists.Add(ArtistMapper.ToDomain(artistDTO));
                }

                result = DataResult<List<Artist>>.SuccessResult(artists);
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
                Artist? artist = ArtistMapper.ToDomain(getByIdResult.Data!);
                result = DataResult<Artist?>.SuccessResult(artist);
            }
            else
            {
                result = DataResult<Artist?>.FailureResult(getByIdResult.ErrorMessage!);
            }

            return result;
        }

        public Result Create(Artist artist)
        {
            Result result;
            ArtistDto artistDTO = ArtistMapper.ToArtistDTO(artist);
            Result createResult = _artistDal.Create(artistDTO);

            if (createResult.Success)
            {
                result = Result.SuccessResult();
            }
            else
            {
                result = Result.FailureResult(createResult.ErrorMessage!);
            }

            return result;
        }

        public Result Update(Artist artist)
        {
            Result result;
            ArtistDto artistDTO = ArtistMapper.ToArtistDTO(artist);
            Result updateResult = _artistDal.Update(artistDTO);

            if (updateResult.Success)
            {
                result = Result.SuccessResult();
            }
            else
            {
                result = Result.FailureResult(updateResult.ErrorMessage!);
            }

            return result;
        }

        public Result Delete(Artist artist)
        {
            Result result;
            if (artist.CanBeDeleted())
            {
                Result deleteResult = _artistDal.Delete(artist.ArtistId);

                if (deleteResult.Success)
                {
                    result = Result.SuccessResult();
                }
                else
                {
                    result = Result.FailureResult(deleteResult.ErrorMessage!);
                }
            }
            else
            {
                result = Result.FailureResult("Artist cannot be deleted");
            }

            return result;
        }
    }
}
