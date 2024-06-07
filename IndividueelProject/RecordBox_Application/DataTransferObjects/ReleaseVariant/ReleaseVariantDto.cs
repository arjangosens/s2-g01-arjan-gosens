using RecordBox_Application.DataTransferObjects.ReleaseVariantImage;
using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.ReleaseVariant
{
    public record ReleaseVariantDto
    {
        public required Guid ReleaseVariantId { get; init; }
        public required Guid ReleaseId { get; init; }
        public required ReleaseFormat Format { get; init; }
        public required DateOnly ReleaseDate { get; init; }
        public required string Location { get; init; }
        public string? Barcode { get; init; }
        public string? Notes { get; init; }
        public string? Color { get; init; }
        public int? Rpm { get; init; }
        public bool? Is180Gram { get; init; }
        public List<ReleaseVariantImageCreationDto> Images { get; init; } = new List<ReleaseVariantImageCreationDto>();

    }
}
