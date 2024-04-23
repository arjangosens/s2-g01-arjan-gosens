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
                ReleaseVariantImage? thumbnail = null;
                ReleaseVariantImageInfoDto? imageDto = _releaseVariantImageDal.GetByReleaseVariantId(dto.ReleaseVariantId, thumbnailOnly: true).FirstOrDefault();

                if (imageDto != null)
                {
                    thumbnail = ReleaseVariantImageMapper.ToDomain(imageDto);
                }
                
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
                ReleaseDto? releaseDto = _releaseDal.GetById(releaseVariantDTO.ReleaseId);
                if (releaseDto != null)
                {
                    Release? release = ReleaseMapper.ToDomain(releaseDto);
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
    }
}
