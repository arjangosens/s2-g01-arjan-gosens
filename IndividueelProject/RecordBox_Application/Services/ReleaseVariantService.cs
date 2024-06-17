using FluentValidation.Results;
using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Application.Interfaces;
using RecordBox_Application.MapperExtensions;
using RecordBox_Application.Utilities;
using RecordBox_Application.Validators;
using RecordBox_Domain.Entities;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Services
{
    public class ReleaseVariantService
    {
        private readonly IReleaseVariantDal _releaseVariantDal;
        private readonly IReleaseDal _releaseDal;
        private readonly IReleaseVariantImageDal _releaseVariantImageDal;
        private readonly ReleaseVariantValidator _releaseVariantValidator;

        public ReleaseVariantService(IReleaseVariantDal releaseVariantDal, IReleaseDal releaseDal, IReleaseVariantImageDal rvImageDal)
        {
            _releaseVariantDal = releaseVariantDal;
            _releaseDal = releaseDal;
            _releaseVariantImageDal = rvImageDal;
            _releaseVariantValidator = new ReleaseVariantValidator();
        }

        public DataResult<List<ReleaseVariant>> GetByRelease(Release release)
        {
            DataResult<List<ReleaseVariant>> result;

            ValidationResult releaseValidationResult = new ReleaseValidator().Validate(release);

            if (releaseValidationResult.IsValid)
            {
                List<ReleaseVariant> releaseVariants = [];
                DataResult<List<ReleaseVariantCollectionItemDto>> getReleaseVariantsResult = _releaseVariantDal.GetByRelease(release.ReleaseId);

                if (getReleaseVariantsResult.Success && getReleaseVariantsResult.Data != null)
                {
                    foreach (ReleaseVariantCollectionItemDto dto in getReleaseVariantsResult.Data)
                    {
                        ReleaseVariantImage? thumbnail = GetThumbnail(dto.ReleaseVariantId);
                        releaseVariants.Add(dto.ToDomain(release, thumbnail));
                    }

                    result = ValidationUtils.ValidateReleaseVariants(releaseVariants).ToDataResult(releaseVariants)!;
                }
                else
                {
                    result = DataResult<List<ReleaseVariant>>.FailureResult(getReleaseVariantsResult.ErrorMessage ?? ErrorMessage.GenericError);
                }
            }
            else
            {
                result = DataResult<List<ReleaseVariant>>.FailureResult(releaseValidationResult.ToString());
            }

            return result;
        }

        public DataResult<ReleaseVariant?> GetById(Guid id, bool includeImages = false)
        {
            DataResult<ReleaseVariant?> result;
            DataResult<ReleaseVariantDto?> getReleaseVariantResult = _releaseVariantDal.GetById(id);

            if (getReleaseVariantResult.IsSuccessWithData())
            {
                ReleaseVariantDto releaseVariantDto = getReleaseVariantResult.Data!;
                DataResult<Release?> getReleaseByIdResult = GetReleaseById(releaseVariantDto.ReleaseId);

                if (getReleaseByIdResult.IsSuccessWithData())
                {
                    Release? release = getReleaseByIdResult.Data!;
                    List<ReleaseVariantImage>? images = null;

                    if (includeImages)
                    {
                        DataResult<List<ReleaseVariantImage>> getImagesResult = GetImages(id);

                        if (getImagesResult.IsSuccessWithData())
                        {
                            images = getImagesResult.Data!;
                        }
                    }

                    try
                    {
                        ReleaseVariant releaseVariant = releaseVariantDto.ToDomain(release, images);
                        result = _releaseVariantValidator.Validate(releaseVariant).ToDataResult(releaseVariant)!;
                    }
                    catch (ArgumentException e)
                    {
                        result = DataResult<ReleaseVariant?>.FailureResult(e.Message);
                    }
                }
                else
                {
                    result = DataResult<ReleaseVariant?>.FailureResult("Release not found for ReleaseVariant");
                }
            }
            else
            {
                result = DataResult<ReleaseVariant?>.FailureResult(getReleaseVariantResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        public DataResult<List<ReleaseVariant>> GetByUser(Guid userId)
        {
            DataResult<List<ReleaseVariant>> result;
            DataResult<List<ReleaseVariantCollectionItemDto>> releaseVariantDTOs = _releaseVariantDal.GetByUser(userId);

            if (releaseVariantDTOs.IsSuccessWithData())
            {
                List<ReleaseVariant> releaseVariants = [];
                bool isReleaseNotFound = false;

                foreach (ReleaseVariantCollectionItemDto dto in releaseVariantDTOs.Data!)
                {
                    DataResult<Release?> getReleaseByIdResult = GetReleaseById(dto.ReleaseId);

                    if (getReleaseByIdResult.IsSuccessWithData())
                    {
                        ReleaseVariantImage? thumbnail = GetThumbnail(dto.ReleaseVariantId);
                        releaseVariants.Add(dto.ToDomain(getReleaseByIdResult.Data!, thumbnail));
                    }
                    else
                    {
                        isReleaseNotFound = true;
                        break;
                    }
                }

                if (!isReleaseNotFound)
                {
                    result = ValidationUtils.ValidateReleaseVariants(releaseVariants).ToDataResult(releaseVariants)!;
                }
                else
                {
                    result = DataResult<List<ReleaseVariant>>.FailureResult("Release not found for ReleaseVariant");
                }
            }
            else
            {
                result = DataResult<List<ReleaseVariant>>.FailureResult(releaseVariantDTOs.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        public Result Create(ReleaseVariant releaseVariant)
        {
            Result result = _releaseVariantValidator.Validate(releaseVariant).ToResult();

            if (result.Success)
            {
                result = _releaseVariantDal.Create(releaseVariant.ToReleaseVariantDto());
            }

            return result;
        }

        public Result Update(ReleaseVariant releaseVariant)
        {
            Result result = _releaseVariantValidator.Validate(releaseVariant).ToResult();

            if (result.Success)
            {
                result = _releaseVariantDal.Update(releaseVariant.ToReleaseVariantDto());
            }

            return result;
        }

        public Result Delete(Guid id)
        {
            return _releaseVariantDal.Delete(id);
        }

        public Result AddImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            Result result;
            Result imageValidationResult = ValidationUtils.ValidateRVImage(image, requireData: true).ToResult();
            Result releaseValidationResult = _releaseVariantValidator.Validate(releaseVariant).ToResult();

            if (!imageValidationResult.Success)
            {
                result = imageValidationResult;
            }
            else if (!releaseValidationResult.Success)
            {
                result = releaseValidationResult;
            }
            else if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                result = Result.FailureResult("Image does not belong to ReleaseVariant");
            }
            else
            {
                result = _releaseVariantImageDal.Create(image.ToCreationDto());
            }

            return result;
        }

        public Result RemoveImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            Result result;
            Result imageValidationResult = ValidationUtils.ValidateRVImage(image).ToResult();
            Result releaseValidationResult = _releaseVariantValidator.Validate(releaseVariant).ToResult();

            if (!imageValidationResult.Success)
            {
                result = imageValidationResult;
            }
            else if (!releaseValidationResult.Success)
            {
                result = releaseValidationResult;
            }
            else if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                result = Result.FailureResult("Image does not belong to ReleaseVariant");
            }
            else
            {
                result = _releaseVariantImageDal.Delete(image.RvImageId);
            }

            return result;
        }

        public Result UpdateImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            Result result;
            Result imageValidationResult = ValidationUtils.ValidateRVImage(image, requireData: true).ToResult();
            Result releaseValidationResult = _releaseVariantValidator.Validate(releaseVariant).ToResult();

            if (!imageValidationResult.Success)
            {
                result = imageValidationResult;
            }
            else if (!releaseValidationResult.Success)
            {
                result = releaseValidationResult;
            }
            else if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                result = Result.FailureResult("Image does not belong to ReleaseVariant");
            }
            else
            {
                result = _releaseVariantImageDal.Update(image.ToUpdateDto());
            }

            return result;
        }

        public Result AddToCollection(User user, ReleaseVariant releaseVariant)
        {
            Result result = user.AddToCollection(releaseVariant);
            if (result.Success)
            {
                result = ValidationUtils.ValidateUser(user).ToResult();
                if (result.Success)
                {
                    result = _releaseVariantValidator.Validate(releaseVariant).ToResult();
                    if (result.Success)
                    {
                        result = _releaseVariantDal.AddToCollection(user.UserId, releaseVariant.ReleaseVariantId);
                    }
                }
            }

            return result;
        }

        public Result RemoveFromCollection(User user, ReleaseVariant releaseVariant)
        {
            Result result = user.RemoveFromCollection(releaseVariant);
            if (result.Success)
            {
                result = ValidationUtils.ValidateUser(user).ToResult();
                if (result.Success)
                {
                    result = _releaseVariantValidator.Validate(releaseVariant).ToResult();
                    if (result.Success)
                    {
                        result = _releaseVariantDal.RemoveFromCollection(user.UserId, releaseVariant.ReleaseVariantId);
                    }
                }
            }

            return result;
        }

        public DataResult<bool> CheckIfInCollection(User user, ReleaseVariant releaseVariant)
        {
            DataResult<bool> result = ValidationUtils.ValidateUser(user).ToDataResult(false)!;
            if (result.Success)
            {
                result = _releaseVariantValidator.Validate(releaseVariant).ToDataResult(false)!;
                if (result.Success)
                {
                    result = _releaseVariantDal.CheckIfInCollection(user.UserId, releaseVariant.ReleaseVariantId);
                }
            }

            return result;
        }

        private ReleaseVariantImage? GetThumbnail(Guid releaseVariantId)
        {
            ReleaseVariantImage? thumbnail = null;
            DataResult<List<ReleaseVariantImageInfoDto>> result = _releaseVariantImageDal.GetByReleaseVariantId(releaseVariantId, thumbnailOnly: true);

            if (result.Success && result.Data != null)
            {
                ReleaseVariantImageInfoDto? imageDto = result.Data.FirstOrDefault();

                if (imageDto != null)
                {
                    thumbnail = imageDto.ToDomain();
                }
            }

            return thumbnail;
        }

        private DataResult<Release?> GetReleaseById(Guid releaseId)
        {
            DataResult<Release?> result;
            DataResult<ReleaseDto?> getReleaseByIdResult = _releaseDal.GetById(releaseId);

            if (getReleaseByIdResult.IsSuccessWithData())
            {
                Release release = getReleaseByIdResult.Data!.ToDomain();
                result = new ReleaseValidator().Validate(release).ToDataResult(release)!;
            }
            else
            {
                result = DataResult<Release?>.FailureResult(getReleaseByIdResult.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }

        private DataResult<List<ReleaseVariantImage>> GetImages(Guid releaseVariantId)
        {
            DataResult<List<ReleaseVariantImage>> result;
            List<ReleaseVariantImage> images = [];
            DataResult<List<ReleaseVariantImageInfoDto>> imageDtos = _releaseVariantImageDal.GetByReleaseVariantId(releaseVariantId);

            if (imageDtos.Success && imageDtos.Data != null)
            {
                foreach (ReleaseVariantImageInfoDto imageDto in imageDtos.Data)
                {
                    images.Add(imageDto.ToDomain());
                }
                result = ValidationUtils.ValidateRVImages(images).ToDataResult(images)!;
            }
            else
            {
                result = DataResult<List<ReleaseVariantImage>>.FailureResult(imageDtos.ErrorMessage ?? ErrorMessage.GenericError);
            }

            return result;
        }
    }
}
