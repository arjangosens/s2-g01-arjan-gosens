using RecordBox_Application.DataTransferObjects.Release;
using RecordBox_Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordBox_Application.DataTransferObjects.Artist
{
    public record ArtistDto
    {
        public required Guid ArtistId { get; init; }
        public required string Name { get; init; }
        public string? Description { get; init; }
        public string? ImageUrl { get; init; }
    }
}
