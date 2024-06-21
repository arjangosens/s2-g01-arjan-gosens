using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.MapperExtensions
{
    public static class ReleaseVariantImageMapperExtensions
    {
        public static ReleaseVariantImage ToDomain(this ReleaseVariantImageInfoDto dto)
        {
            return new ReleaseVariantImage(dto.RvImageId, dto.ReleaseVariantId, dto.Name, dto.IsThumbnail);
        }

        public static ReleaseVariantImageInfoDto ToInfoDto(this ReleaseVariantImage releaseVariantImage)
        {
            return new ReleaseVariantImageInfoDto()
            {
                RvImageId = releaseVariantImage.RvImageId,
                ReleaseVariantId = releaseVariantImage.ReleaseVariantId,
                Name = releaseVariantImage.Name,
                IsThumbnail = releaseVariantImage.IsThumbnail
            };
        }

        public static ReleaseVariantImageCreationDto ToCreationDto(this ReleaseVariantImage releaseVariantImage)
        {
            if (releaseVariantImage.Data == null)
            {
                throw new ArgumentNullException("releaseVariantImage.Data cannot be null");
            }

            return new ReleaseVariantImageCreationDto()
            {
                RvImageId = releaseVariantImage.RvImageId,
                ReleaseVariantId = releaseVariantImage.ReleaseVariantId,
                Name = releaseVariantImage.Name,
                IsThumbnail = releaseVariantImage.IsThumbnail,
                Data = releaseVariantImage.Data
            };
        }

        public static ReleaseVariantImageUpdateDto ToUpdateDto(this ReleaseVariantImage releaseVariantImage)
        {
            if (releaseVariantImage.Data == null)
            {
                throw new ArgumentNullException("releaseVariantImage.Data cannot be null");
            }

            return new ReleaseVariantImageUpdateDto()
            {
                RvImageId = releaseVariantImage.RvImageId,
                Name = releaseVariantImage.Name,
                IsThumbnail = releaseVariantImage.IsThumbnail,
                Data = releaseVariantImage.Data
            };
        }
    }
}
