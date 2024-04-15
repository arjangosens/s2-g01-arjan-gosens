using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.ReleaseVariantImage
{
    public record ReleaseVariantImageCreationDto
    {
        public required Guid RvImageId { get; init; }
        public required Guid ReleaseVariantId { get; init; }
        public required string Name { get; init; }
        public required bool IsThumbnail { get; init; }
        public required byte[] Data { get; init; }
    }
}
