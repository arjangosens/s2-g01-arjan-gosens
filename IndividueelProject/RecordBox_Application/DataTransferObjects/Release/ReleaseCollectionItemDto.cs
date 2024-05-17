using RecordBox_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Release
{
    public record ReleaseCollectionItemDto
    {
        public required Guid ReleaseId { get; init; }
        public required string Name { get; init; }
        public required ReleaseType ReleaseType { get; init; }
        public string? ImageUrl { get; init; }
        public DateOnly? ReleaseDate { get; init; }
    }
}
