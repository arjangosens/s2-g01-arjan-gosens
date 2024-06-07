using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.ReleaseVariant
{
    public record ReleaseVariantCollectionItemDto
    {
        public required Guid ReleaseVariantId { get; init; }
        public required Guid ReleaseId { get; init; }
        public required ReleaseFormat Format { get; init; }
        public required DateOnly ReleaseDate { get; init; }
        public required string Location { get; init; }
        public byte[]? Thumbnail { get; init; }
    }
}
