using RecordBox_Application.Services;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using RecordBox_WebApp.ViewModels.ReleaseVariant;

namespace RecordBox_WebApp.Handlers
{
    public class ReleaseVariantHandler
    {
        private readonly ReleaseVariantService _releaseVariantService;

        public ReleaseVariantHandler(ReleaseVariantService releaseVariantService)
        {
            _releaseVariantService = releaseVariantService;
        }

        public DataResult<List<ReleaseVariantItemVM>> GetVariantVMsOfRelease(Release release, User? loggedInUser)
        {
            DataResult<List<ReleaseVariantItemVM>> result;
            DataResult<List<ReleaseVariant>> getVariantsByReleaseResult = _releaseVariantService.GetByRelease(release);
            if (getVariantsByReleaseResult.IsSuccessWithData())
            {
                List<ReleaseVariantItemVM> variantItemVMs = [];
                List<ReleaseVariant> releaseVariants = getVariantsByReleaseResult.Data!;
                foreach (ReleaseVariant releaseVariant in releaseVariants)
                {
                    Guid? thumbnailId = null;
                    bool isInUserCollection = false;
                    if (releaseVariant.Images.Count > 0)
                    {
                        thumbnailId = releaseVariant.Images[0].RvImageId;
                    }

                    if (loggedInUser != null)
                    {
                        DataResult<bool> isInCollectionResult = _releaseVariantService.CheckIfInCollection(loggedInUser, releaseVariant);
                        if (isInCollectionResult.Success)
                        {
                            isInUserCollection = isInCollectionResult.Data;
                        }
                    }

                    variantItemVMs.Add(new ReleaseVariantItemVM()
                    {
                        ReleaseVariantId = releaseVariant.ReleaseVariantId,
                        Format = releaseVariant.Format,
                        ReleaseDate = releaseVariant.ReleaseDate,
                        Location = releaseVariant.Location,
                        ThumbnailId = thumbnailId,
                        IsInUserCollection = isInUserCollection
                    });
                }

                result = DataResult<List<ReleaseVariantItemVM>>.SuccessResult(variantItemVMs);
            }
            else
            {
                result = DataResult<List<ReleaseVariantItemVM>>.FailureResult(getVariantsByReleaseResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }
    }
}
