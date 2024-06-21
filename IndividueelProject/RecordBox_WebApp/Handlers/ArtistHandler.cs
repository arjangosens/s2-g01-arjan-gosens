using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.Artist;

namespace RecordBox_WebApp.Handlers
{
    public class ArtistHandler
    {
        private readonly ArtistService _artistService;

        public ArtistHandler(ArtistService artistService)
        {
            _artistService = artistService;
        }

        public DataResult<List<ArtistItemVM>> GetReleaseArtistVMs(Guid releaseId, bool? isMainArtist)
        {
            DataResult<List<ArtistItemVM>> result;
            DataResult<List<Artist>> getArtistsByReleaseResult = _artistService.GetByRelease(releaseId, isMainArtist);

            if (getArtistsByReleaseResult.Success)
            {
                List<Artist> artists = getArtistsByReleaseResult.Data!;
                List<ArtistItemVM> artistItemVMs = [];

                foreach (Artist artist in artists)
                {
                    artistItemVMs.Add(new ArtistItemVM()
                    {
                        ArtistId = artist.ArtistId,
                        Name = artist.Name,
                        ImageUrl = artist.ImageUrl
                    });
                }

                result = DataResult<List<ArtistItemVM>>.SuccessResult(artistItemVMs);
            }
            else
            {
                result = DataResult<List<ArtistItemVM>>.FailureResult(getArtistsByReleaseResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        public DataResult<List<ArtistItemVM>> GetAllArtistVMs()
        {
            DataResult<List<ArtistItemVM>> result;
            DataResult<List<Artist>> allArtistsResult = _artistService.GetAll();

            if (allArtistsResult.IsSuccessWithData())
            {
                List<ArtistItemVM> artistItemVMs = [];
                foreach (Artist artist in allArtistsResult.Data!)
                {
                    artistItemVMs.Add(new ArtistItemVM()
                    {
                        ArtistId = artist.ArtistId,
                        Name = artist.Name,
                        ImageUrl = artist.ImageUrl
                    });
                }

                result = DataResult<List<ArtistItemVM>>.SuccessResult(artistItemVMs);
            }
            else
            {
                result = DataResult<List<ArtistItemVM>>.FailureResult(allArtistsResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }
    }
}
