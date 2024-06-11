using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Domain.Entities;

namespace RecordBox_Application.MapperExtensions
{
    public static class ReleaseVariantMapperExtensions
    {
        public static ReleaseVariant ToDomain(this ReleaseVariantCollectionItemDto dto, Release release, ReleaseVariantImage? thumbnail)
        {
            if (dto.ReleaseId != release.ReleaseId)
            {
                throw new ArgumentException("ReleaseId does not match the ReleaseId of the Release object");
            }

            ReleaseVariant releaseVariant = new(dto.ReleaseVariantId, release, dto.Format, dto.ReleaseDate, dto.Location);

            if (thumbnail != null)
            {
                releaseVariant.AddImage(thumbnail);
            }

            return releaseVariant;
        }

        public static ReleaseVariant ToDomain(this ReleaseVariantDto dto, Release release, List<ReleaseVariantImage>? images = null)
        {
            if (dto.ReleaseId != release.ReleaseId)
            {
                throw new ArgumentException("ReleaseId does not match the ReleaseId of the Release object");
            }

            ReleaseVariant releaseVariant = new(dto.ReleaseVariantId, release, dto.Format, dto.ReleaseDate, dto.Location)
            {
                Barcode = dto.Barcode,
                Notes = dto.Notes,
                Color = dto.Color,
                Rpm = dto.Rpm,
                Is180Gram = dto.Is180Gram
            };

            if (images != null)
            {
                foreach (ReleaseVariantImage image in images)
                {
                    releaseVariant.AddImage(image);
                }
            }

            return releaseVariant;
        }

        public static ReleaseVariantDto ToReleaseVariantDto(this ReleaseVariant releaseVariant)
        {
            return new ReleaseVariantDto
            {
                ReleaseVariantId = releaseVariant.ReleaseVariantId,
                ReleaseId = releaseVariant.Release.ReleaseId,
                Format = releaseVariant.Format,
                ReleaseDate = releaseVariant.ReleaseDate,
                Location = releaseVariant.Location,
                Barcode = releaseVariant.Barcode,
                Notes = releaseVariant.Notes,
                Color = releaseVariant.Color,
                Rpm = releaseVariant.Rpm,
                Is180Gram = releaseVariant.Is180Gram
            };
        }
    }
}
