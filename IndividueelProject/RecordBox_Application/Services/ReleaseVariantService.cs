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

        public List<ReleaseVariant> GetByRelease(Release release)
        {
            List<ReleaseVariant> releaseVariants = [];
            List<ReleaseVariantCollectionItemDto> releaseVariantDTOs = _releaseVariantDal.GetByRelease(release.ReleaseId);

            foreach (ReleaseVariantCollectionItemDto dto in releaseVariantDTOs)
            {
                ReleaseVariantImage? thumbnail = GetThumbnail(dto.ReleaseVariantId);
                releaseVariants.Add(ReleaseVariantMapper.ToDomain(dto, release, thumbnail));
            }

            return releaseVariants;
        }

        public ReleaseVariant? GetById(Guid id, bool includeImages = false)
        {
            ReleaseVariant? releaseVariant = null;
            ReleaseVariantDto? releaseVariantDTO = _releaseVariantDal.GetById(id);

            if (releaseVariantDTO != null)
            {
                DataResult<ReleaseDto?> getReleaseByIdResult = _releaseDal.GetById(releaseVariantDTO.ReleaseId);

                if (getReleaseByIdResult.Success && getReleaseByIdResult.Data != null)
                {
                    Release? release = ReleaseMapper.ToDomain(getReleaseByIdResult.Data);
                    List<ReleaseVariantImage>? images = null;

                    if (includeImages)
                    {
                        images = [];
                        List<ReleaseVariantImageInfoDto> imageDtos = _releaseVariantImageDal.GetByReleaseVariantId(id);

                        foreach (ReleaseVariantImageInfoDto imageDto in imageDtos)
                        {
                            images.Add(ReleaseVariantImageMapper.ToDomain(imageDto));
                        }
                    }

                    releaseVariant = ReleaseVariantMapper.ToDomain(releaseVariantDTO, release, images);
                }
                else
                {
                    throw new ArgumentException("Release not found for ReleaseVariant");
                }
            }

            return releaseVariant;
        }

        public List<ReleaseVariant> GetByUser(Guid userId)
        {
            List<ReleaseVariant> releaseVariants = [];
            List<ReleaseVariantCollectionItemDto> releaseVariantDTOs = _releaseVariantDal.GetByUser(userId);

            foreach (ReleaseVariantCollectionItemDto dto in releaseVariantDTOs)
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
                    throw new ArgumentException("Release not found for ReleaseVariant");
                }
            }

            return releaseVariants;
        }

        public void Create(ReleaseVariant releaseVariant)
        {
            _releaseVariantDal.Create(ReleaseVariantMapper.ToReleaseVariantDto(releaseVariant));
        }

        public void Update(ReleaseVariant releaseVariant)
        {
            _releaseVariantDal.Update(ReleaseVariantMapper.ToReleaseVariantDto(releaseVariant));
        }

        public void Delete(Guid id)
        {
            _releaseVariantDal.Delete(id);
        }

        public void AddImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                throw new ArgumentException("Image does not belong to ReleaseVariant");
            }
            else if (image.Data == null)
            {
                throw new ArgumentException("Image data cannot be null");
            }

            _releaseVariantImageDal.Create(ReleaseVariantImageMapper.ToCreationDto(image));
        }

        public void RemoveImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                throw new ArgumentException("Image does not belong to ReleaseVariant");
            }

            _releaseVariantImageDal.Delete(image.RvImageId);
        }

        public void UpdateImage(ReleaseVariant releaseVariant, ReleaseVariantImage image)
        {
            if (image.ReleaseVariantId != releaseVariant.ReleaseVariantId)
            {
                throw new ArgumentException("Image does not belong to ReleaseVariant");
            }
            else if (image.Data == null)
            {
                throw new ArgumentException("Image data cannot be null");
            }

            _releaseVariantImageDal.Update(ReleaseVariantImageMapper.ToUpdateDto(image));
        }

        public void AddToCollection(User user, ReleaseVariant releaseVariant)
        {
            user.AddToCollection(releaseVariant);
            _releaseVariantDal.AddToCollection(user.UserId, releaseVariant.ReleaseVariantId);
        }

        public void RemoveFromCollection(User user, ReleaseVariant releaseVariant)
        {
            user.RemoveFromCollection(releaseVariant);
            _releaseVariantDal.RemoveFromCollection(user.UserId, releaseVariant.ReleaseVariantId);
        }

        public bool CheckIfInCollection(User user, ReleaseVariant releaseVariant)
        {
            return _releaseVariantDal.CheckIfInCollection(user.UserId, releaseVariant.ReleaseVariantId);
        }

        private ReleaseVariantImage? GetThumbnail(Guid releaseVariantId)
        {
            ReleaseVariantImage? thumbnail = null;
            ReleaseVariantImageInfoDto? imageDto = _releaseVariantImageDal.GetByReleaseVariantId(releaseVariantId, thumbnailOnly: true).FirstOrDefault();

            if (imageDto != null)
            {
                thumbnail = ReleaseVariantImageMapper.ToDomain(imageDto);
            }

            return thumbnail;
        }
    }
}
