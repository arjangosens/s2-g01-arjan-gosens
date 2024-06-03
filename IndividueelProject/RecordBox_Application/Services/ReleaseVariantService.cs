using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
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
    public class ReleaseVariantService
    {
        private readonly IReleaseVariantDal _releaseVariantDal;
        private readonly IReleaseDal _releaseDal;
        private readonly IReleaseVariantImageDal _releaseVariantImageDal;

        public ReleaseVariantService(IReleaseVariantDal releaseVariantDal, IReleaseDal releaseDal, IReleaseVariantImageDal rvImageDal)
        {
            _releaseVariantDal = releaseVariantDal;
            _releaseDal = releaseDal;
            _releaseVariantImageDal = rvImageDal;
        }

        public DataResult<List<ReleaseVariant>> GetByRelease(Release release)
        {
            DataResult<List<ReleaseVariant>> result;
            List<ReleaseVariant> releaseVariants = [];
            DataResult<List<ReleaseVariantCollectionItemDto>> getReleaseVariantsResult = _releaseVariantDal.GetByRelease(release.ReleaseId);

            if (getReleaseVariantsResult.Success && getReleaseVariantsResult.Data != null)
            {
                foreach (ReleaseVariantCollectionItemDto dto in getReleaseVariantsResult.Data)
                {
                    ReleaseVariantImage? thumbnail = GetThumbnail(dto.ReleaseVariantId);
                    releaseVariants.Add(ReleaseVariantMapper.ToDomain(dto, release, thumbnail));
                }
                result = DataResult<List<ReleaseVariant>>.SuccessResult(releaseVariants);
            }
            else
            {
                result = DataResult<List<ReleaseVariant>>.FailureResult(getReleaseVariantsResult.ErrorMessage ?? "Something went wrong");
            }

            return result;
        }

        public DataResult<ReleaseVariant?> GetById(Guid id, bool includeImages = false)
        {
            DataResult<ReleaseVariant?> result;
            DataResult<ReleaseVariantDto?> getReleaseVariantResult = _releaseVariantDal.GetById(id);

            if (getReleaseVariantResult.Success && getReleaseVariantResult.Data != null)
            {
                ReleaseVariantDto releaseVariantDto = getReleaseVariantResult.Data;
                DataResult<ReleaseDto?> getReleaseByIdResult = _releaseDal.GetById(releaseVariantDto.ReleaseId);

                if (getReleaseByIdResult.Success && getReleaseByIdResult.Data != null)
                {
                    Release? release = ReleaseMapper.ToDomain(getReleaseByIdResult.Data);
                    List<ReleaseVariantImage>? images = null;

                    if (includeImages)
                    {
                        images = [];
                        DataResult<List<ReleaseVariantImageInfoDto>> imageDtos = _releaseVariantImageDal.GetByReleaseVariantId(id);

                        if (imageDtos.Success && imageDtos.Data != null)
                        {
                            foreach (ReleaseVariantImageInfoDto imageDto in imageDtos.Data)
                            {
                                images.Add(ReleaseVariantImageMapper.ToDomain(imageDto));
                            }
                        }
                    }

                    try
                    {
                        ReleaseVariant releaseVariant = ReleaseVariantMapper.ToDomain(releaseVariantDto, release, images);
                        result = DataResult<ReleaseVariant?>.SuccessResult(releaseVariant);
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
                result = DataResult<ReleaseVariant?>.FailureResult(getReleaseVariantResult.ErrorMessage ?? "Something went wrong");
            }

            return result;
        }

        public DataResult<List<ReleaseVariant>> GetByUser(Guid userId)
        {
            DataResult<List<ReleaseVariant>> result;
            DataResult<List<ReleaseVariantCollectionItemDto>> releaseVariantDTOs = _releaseVariantDal.GetByUser(userId);

            if (releaseVariantDTOs.Success && releaseVariantDTOs.Data != null)
            {
                List<ReleaseVariant> releaseVariants = [];
                bool isReleaseNotFound = false;

                foreach (ReleaseVariantCollectionItemDto dto in releaseVariantDTOs.Data)
                {
                    DataResult<ReleaseDto?> getReleaseByIdResult = _releaseDal.GetById(dto.ReleaseId);

                    if (getReleaseByIdResult.Success && getReleaseByIdResult.Data != null)
                    {
                        Release release = ReleaseMapper.ToDomain(getReleaseByIdResult.Data);
                        ReleaseVariantImage? thumbnail = GetThumbnail(dto.ReleaseVariantId);
                        releaseVariants.Add(ReleaseVariantMapper.ToDomain(dto, release, thumbnail));
                    }
                    else
                    {
                        isReleaseNotFound = true;
                        break;
                    }
                }

                if (!isReleaseNotFound)
                {
                    result = DataResult<List<ReleaseVariant>>.SuccessResult(releaseVariants);
                }
                else
                {
                    result = DataResult<List<ReleaseVariant>>.FailureResult("Release not found for ReleaseVariant");
                }
            }
            else
            {
                result = DataResult<List<ReleaseVariant>>.FailureResult(releaseVariantDTOs.ErrorMessage ?? "Something went wrong");
            }

            return result;
        }

        public Result Create(ReleaseVariant releaseVariant)
        {
            return _releaseVariantDal.Create(ReleaseVariantMapper.ToReleaseVariantDto(releaseVariant));
        }

        public Result Update(ReleaseVariant releaseVariant)
        {
            return _releaseVariantDal.Update(ReleaseVariantMapper.ToReleaseVariantDto(releaseVariant));
        }

        public Result Delete(Guid id)
        {
            return _releaseVariantDal.Delete(id);
        }

        public Result AddImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            Result result;
            if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                result = Result.FailureResult("Image does not belong to ReleaseVariant");
            }
            else if (image.Data == null)
            {
                result = Result.FailureResult("Image data cannot be null");
            }
            else
            {
                result = _releaseVariantImageDal.Create(ReleaseVariantImageMapper.ToCreationDto(image));
            }

            return result;
        }

        public Result RemoveImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            Result result;
            if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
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
            if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                result = Result.FailureResult("Image does not belong to ReleaseVariant");
            }
            else if (image.Data == null)
            {
                result = Result.FailureResult("Image data cannot be null");
            }
            else
            {
                result = _releaseVariantImageDal.Update(ReleaseVariantImageMapper.ToUpdateDto(image));
            }

            return result;
        }

        public Result AddToCollection(User user, ReleaseVariant releaseVariant)
        {
            Result result = user.AddToCollection(releaseVariant);
            if (result.Success)
            {
                result = _releaseVariantDal.AddToCollection(user.UserId, releaseVariant.ReleaseVariantId);
            }

            return result;
        }

        public Result RemoveFromCollection(User user, ReleaseVariant releaseVariant)
        {
            Result result = user.RemoveFromCollection(releaseVariant);
            if (result.Success)
            {
                result = _releaseVariantDal.RemoveFromCollection(user.UserId, releaseVariant.ReleaseVariantId);
            }

            return result;
        }

        public DataResult<bool> CheckIfInCollection(User user, ReleaseVariant releaseVariant)
        {
            return _releaseVariantDal.CheckIfInCollection(user.UserId, releaseVariant.ReleaseVariantId);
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
                    thumbnail = ReleaseVariantImageMapper.ToDomain(imageDto);
                }
            }

            return thumbnail;
        }
    }
}
