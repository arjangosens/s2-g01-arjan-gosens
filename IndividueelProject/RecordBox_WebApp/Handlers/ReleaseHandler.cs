using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.Release;

namespace RecordBox_WebApp.Handlers
{
    public class ReleaseHandler
    {
        private readonly ReleaseService _releaseService;

        public ReleaseHandler(ReleaseService releaseService)
        {
            _releaseService = releaseService;
        }

        public DataResult<List<ReleaseItemVM>> GetReleaseVMsOfArtist(Guid artistId, bool? isMainArtist)
        {
            DataResult<List<ReleaseItemVM>> result;
            DataResult<List<Release>> releasesResult = _releaseService.GetByArtist(artistId, isMainArtist);

            if (releasesResult.IsSuccessWithData())
            {
                List<ReleaseItemVM> releaseVMs = [];
                foreach (Release release in releasesResult.Data!)
                {
                    releaseVMs.Add(new ReleaseItemVM()
                    {
                        ReleaseId = release.ReleaseId,
                        Name = release.Name,
                        ReleaseType = release.ReleaseType,
                        ImageUrl = release.ImageUrl,
                        ReleaseDate = release.ReleaseDate
                    });
                }

                result = DataResult<List<ReleaseItemVM>>.SuccessResult(releaseVMs);
            }
            else
            {
                result = DataResult<List<ReleaseItemVM>>.FailureResult(releasesResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }
    }
}
