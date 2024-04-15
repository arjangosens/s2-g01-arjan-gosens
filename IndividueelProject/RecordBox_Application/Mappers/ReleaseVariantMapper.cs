using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Application.DataTransferObjects.ReleaseVariant;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.Mappers
{
    public static class ReleaseVariantMapper
    {
        //TODO: Add thumbnail image
        public static ReleaseVariant ToDomain(ReleaseVariantCollectionItemDto dto, Release release)
        {
            return new ReleaseVariant(dto.ReleaseVariantId, release, dto.Format, dto.ReleaseDate, dto.Location);
        }

        public static ReleaseVariant ToDomain(ReleaseVariantDto dto, Release release, List<ReleaseVariantImage>? images = null)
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

        public static ReleaseVariantDto ToReleaseVariantDto(ReleaseVariant releaseVariant)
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
